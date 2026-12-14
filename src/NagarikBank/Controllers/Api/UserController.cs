using NagarikBank.Helpers.Authorization.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NagarikBank.Interfaces;
using NagarikBank.Helpers;
using NagarikBank.Models.User;
using Microsoft.AspNetCore.StaticFiles;
using System.Threading.Tasks;
using System.Web;
using NLog;
using NagarikBank.Models;

namespace NagarikBank.Controllers.Api
{
    [AuthorizeMissing(AuthorizeAttributeTypes.Api)]
    public class UserController : ApiBaseController
    {
        private readonly IUserBL _userBL;
        private readonly ILogger _logger = LogManager.GetCurrentClassLogger();

        public UserController(IUserBL userBL)
        {
            _userBL = userBL;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Produces("image/jpg", "image/png", "image/svg+xml")]
        public IActionResult ProfileImage([FromQuery] string user)
        {
            byte[] file = _userBL.GetProfileImage(user);

            return File(file, GetImageContentType(file));
        }

        private static string GetImageContentType(byte[] file)
        {
            if (file == null || file.Length < 4)
            {
                return "application/octet-stream";
            }

            if (file[0] == 0x89 && file[1] == 0x50 && file[2] == 0x4E && file[3] == 0x47)
            {
                return "image/png";
            }

            if (file[0] == 0xFF && file[1] == 0xD8)
            {
                return "image/jpeg";
            }

            if (file[0] == 0x47 && file[1] == 0x49 && file[2] == 0x46)
            {
                return "image/gif";
            }

            if (file[0] == 0x3C)
            {
                return "image/svg+xml";
            }

            return "application/octet-stream";
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Produces("text/plain")]
        public async Task<IActionResult> ProfileImage(NewImageModel image)
        {
            bool success = await _userBL.SetProfileImageUrl(image.Username, image.ImageUrl);
            if (success)
            {
                _logger.Info($"Setting new image for user {image.Username}");
                return Ok("New image set.");
            }
            else
            {
                return BadRequest("Failed to get resource.");
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(AccountBalanceResp), StatusCodes.Status200OK)]
        public IActionResult GetAvailableFunds([FromQuery] string user)
        {
            AccountBalanceResp accountBalance = _userBL.GetAmount(user);

            return Ok(accountBalance);
        }

        // NEW (leo): this is vulnerable to CSRF
        [HttpPost]
        [AuthorizeNormal(AuthorizeAttributeTypes.Api)]        
        [ProducesResponseType(typeof(EmptyResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ProfilePasswordUpdate([FromForm] ChangePasswordReq changePasswordReq)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            bool result = _userBL.ChangePassword(
                HttpContext.GetUserName(),
                changePasswordReq.oldPassword,
                changePasswordReq.newPassword);
            
            if (!result)
            {
                return BadRequest();
            }

            return Ok(new EmptyResult());
        }        
    }
}
