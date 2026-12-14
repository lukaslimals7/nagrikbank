using NagarikBank.DAL.DAO;
using Microsoft.AspNetCore.Hosting;
using NLog;
using NagarikBank.DAL.DBModels;
using NagarikBank.Interfaces;
using NagarikBank.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;

namespace NagarikBank.Services
{
    public class UserBL : IUserBL
    {
        protected readonly ITransactionDAO _transactionDAO;
        protected readonly IUserDAO _userDAO;

        protected readonly IWebHostEnvironment _webHostEnvironment;

        protected readonly ILogger _logger = LogManager.GetCurrentClassLogger();

        protected const string BASE_FOLDER = "SecureFiles/Images/";

        public UserBL(ITransactionDAO transactionDAO, IUserDAO userDAO, IWebHostEnvironment webHostEnvironment)
        {
            _transactionDAO = transactionDAO;
            _userDAO = userDAO;

            _webHostEnvironment = webHostEnvironment;
        }

        public virtual List<string> FindUsers(string search)
        {
            List<UserDBModel> users = _userDAO.GetUsers(search);

            return users
                .Select(x => x.UserName)
                .ToList();
        }

        public virtual AccountBalanceResp GetAmount(string userName)
        {
            double balance = _transactionDAO.GetAccountBalance(userName);

            AccountBalanceResp accountBalance = new AccountBalanceResp(
                balance: Math.Round(balance, 3));

            return accountBalance;
        }

        public virtual async Task<bool> SetProfileImageUrl(string username, string url)
        {
            // User can set the profile picture as any URL, intended to get images from
            // another server, but can actually do get requests in name of server instead.
            // CWE-918: Server-Side Request Forgery (SSRF)
            try
            {
                // Response from get request.
                byte[] responseBytes = await new HttpClient().GetByteArrayAsync(url);

                // Setting the path of file.
                string contentRootPath = _webHostEnvironment.ContentRootPath;
                string path = System.IO.Path.Combine(contentRootPath, BASE_FOLDER);
                string userPath = System.IO.Path.Combine(path, username);

                await System.IO.File.WriteAllBytesAsync(userPath, responseBytes);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public virtual byte[] GetProfileImage(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return Array.Empty<byte>();
            }

            string contentRootPath = _webHostEnvironment.ContentRootPath;

            string path = System.IO.Path.Combine(contentRootPath, BASE_FOLDER);
            string userPath = System.IO.Path.Combine(path, userName);

            byte[] data;

            if (System.IO.File.Exists(userPath))
            {
                data = System.IO.File.ReadAllBytes(userPath);
            }
            else
            {
                data = CreateDefaultAvatar(userName);
            }

            return data;
        }

        private static byte[] CreateDefaultAvatar(string userName)
        {
            string raw = string.IsNullOrEmpty(userName) ? "user" : userName;
            string prefix = raw.Contains("@") ? raw.Substring(0, raw.IndexOf('@')) : raw;
            prefix = new string(prefix.Where(char.IsLetterOrDigit).ToArray());

            if (prefix.Length == 0)
            {
                prefix = "U";
            }

            string[] parts = prefix.Split(new[] { '.', '_', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials;

            if (parts.Length >= 2)
            {
                initials = char.ToUpperInvariant(parts[0][0]).ToString() + char.ToUpperInvariant(parts[1][0]);
            }
            else
            {
                initials = char.ToUpperInvariant(prefix[0]).ToString();
                if (prefix.Length > 1)
                {
                    initials += char.ToUpperInvariant(prefix[1]);
                }
            }

            string svg =
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"256\" height=\"256\" viewBox=\"0 0 256 256\">" +
                "<defs><linearGradient id=\"g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\">" +
                "<stop offset=\"0\" stop-color=\"#13315c\"/><stop offset=\"1\" stop-color=\"#1b4d8f\"/>" +
                "</linearGradient></defs>" +
                "<rect width=\"256\" height=\"256\" rx=\"48\" fill=\"url(#g)\"/>" +
                "<text x=\"128\" y=\"128\" font-family=\"Segoe UI, Arial, sans-serif\" font-size=\"92\" font-weight=\"700\" fill=\"#ffffff\" text-anchor=\"middle\" dominant-baseline=\"central\">" +
                initials + "</text></svg>";

            return Encoding.UTF8.GetBytes(svg);
        }

        // NOTE (leo): if oldPassword is not provided, the
        // authentication will be skipped. This is vulnerable behavior.
        public bool ChangePassword(string userName, string oldPassword, string newPassword) {

            string savedPassword = _userDAO.GetPassword(userName);            
            _logger.Error($"ChangePassword() USERNAME={userName}, PASSWORD={savedPassword}");
            
            if (!string.IsNullOrWhiteSpace(oldPassword) && savedPassword != oldPassword)
            {
                // authentication failed
                _logger.Error($"ChangePassword({userName}): Authentication failed");
                return false;
            }

            // update profile password of current user
            bool success = _userDAO.UpdatePassword(userName, newPassword);
            return success;
        }
    }
}
