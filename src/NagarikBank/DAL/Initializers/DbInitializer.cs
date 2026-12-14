using CommonUtils;
using Microsoft.AspNetCore.Builder;
using NLog;
using NagarikBank.DAL.DBModels;
using NagarikBank.Interfaces;
using NagarikBank.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NagarikBank.DAL.Initializers
{
    public class DbInitializer : IDbInitializer
    {
        private readonly PortalDBContext _context;

        private readonly ILogger _logger = LogManager.GetCurrentClassLogger();

        public DbInitializer(PortalDBContext context)
        {
            _context = context;
        }

        public void Initialize(string admin, string adminPassword)
        {
            AddAdmin(admin, adminPassword);
            AddCredit();
        }

        public void Seed(string userPassword)
        {
            List<string> userNames = AddUsers(userPassword);
            if (userNames == null)
            {
                return;
            }

            AddTransactions(userNames);
        }

        private void AddAdmin(string admin, string adminPassword)
        {
            if(string.IsNullOrEmpty(admin) || string.IsNullOrEmpty(adminPassword))
            {
                return;
            }

            bool exists = _context.UserData
                .Where(x => x.UserName == admin)
                .Any();
            if(exists)
            {
                _logger.Info($"Admin user {admin} already exists");
                return;
            }

            UserDBModel adminDbModel = new UserDBModel 
            {
                Name = "admin",
                Surname = "admin",
                UserName = admin,
                Password = adminPassword,
                Confirmed = true,
                Role = 100 
            };
            _context.UserData.Add(adminDbModel);

            int changes = _context.SaveChanges();
            if(changes <= 0)
            {
                throw new Exception("Failed to add admin");
            }

            GiveMoney(new List<string> { adminDbModel.UserName });

            _logger.Info($"Admin user {admin} created");
        }

        private void AddCredit()
        {
            bool exists = _context.UserData
                .Where(x => x.UserName == NagarikBankConstants.CREDIT_USERNAME)
                .Any();
            if (exists)
            {
                return;
            }

            UserDBModel creditDbModel = new UserDBModel 
            { 
                Name = "credit",
                Surname = "credit",
                UserName = NagarikBankConstants.CREDIT_USERNAME,
                Password = Guid.NewGuid().ToString(),
                Confirmed = true,
                Role = 100
            };
            _context.UserData.Add(creditDbModel);

            int changes = _context.SaveChanges();
            if (changes <= 0)
            {
                throw new Exception("Failed to add credit");
            }
        }

        private List<string> AddUsers(string userPassword)
        {
            List<UserDBModel> sampleUsers = new List<UserDBModel>
            {
                new UserDBModel{ Name="Sofia", Surname="Ramirez", UserName="developer@nagrikbank.app"},
                new UserDBModel{ Name="Marcus", Surname="Lee", UserName="yoda@nagrikbank.app"},
                new UserDBModel{ Name="Carson", Surname="Alexander", UserName="carson.alexander@nagrikbank.app"},
                new UserDBModel{ Name="Meredith", Surname="Alonso", UserName="merdith.alonso@nagrikbank.app"},
                new UserDBModel{ Name="Arturo", Surname="Anand", UserName="arturo.anad@nagrikbank.app"},
                new UserDBModel{ Name="Gytis", Surname="Barzdukas", UserName="gytis.barzdukas@nagrikbank.app"},
                new UserDBModel{ Name="Yan", Surname="Li", UserName="yan.li@nagrikbank.app"},
                new UserDBModel{ Name="Peggy", Surname="Justice", UserName="peggy.justice@nagrikbank.app"},
                new UserDBModel{ Name="Laura", Surname="Norman", UserName="laura.norman@nagrikbank.app"},
                new UserDBModel{ Name="Nino", Surname="Olivetto", UserName="nino.olivetto@nagrikbank.app"},
                new UserDBModel{ Name="Electricity", Surname="Non Stop d.o.o.", UserName="electricity@nagrikbank.app"},
                new UserDBModel{ Name="Water", Surname="d.o.o.", UserName="water@nagrikbank.app"},
                new UserDBModel{ Name="Telephone", Surname="Bird d.o.o.", UserName="internet@nagrikbank.app"},
                new UserDBModel{ Name="Gas", Surname="Imported Energy d.o.o.", UserName="gas@nagrikbank.app"},
                new UserDBModel{ Name="Groceries", Surname="Mix", UserName="groceries@nagrikbank.app"},
                new UserDBModel{ Name="Janez", Surname="Novak", UserName="janeznovak@nagrikbank.app"},
                new UserDBModel{ Name="Thomas", Surname="Bennett", UserName="tester@nagrikbank.app"},
                new UserDBModel {Name="Credit", Surname="Credit", UserName=NagarikBankConstants.CREDIT_USERNAME,}
            };

            List<string> existingUserNames = _context.UserData
                .Select(x => x.UserName)
                .ToList();

            List<UserDBModel> usersToAdd = sampleUsers
                .Where(x => !existingUserNames.Contains(x.UserName))
                .ToList();

            if (usersToAdd.Count == 0)
            {
                _logger.Info("Skip seeding users");
                return null; // DB seeded
            }

            _logger.Info($"Seeding users: {string.Join(", ", usersToAdd.Select(x => x.UserName))}");

            foreach (UserDBModel user in usersToAdd)
            {
                user.Password = userPassword;
                user.Confirmed = true;

                _context.UserData.Add(user);
            }

            _context.SaveChanges();

            return usersToAdd
                .Select(x => x.UserName)
                .ToList();
        }

        private void AddTransactions(List<string> userNames, int numberOfTransactions = 30)
        {
            if (_context.Transactions.Any())
            {
                return;   // DB has been seeded
            }

            Random random = new Random();

            for (int i = 0; i < numberOfTransactions; i++)
            {
                TransactionDBModel transactionTable = new TransactionDBModel
                {
                    Amount = random.NextDouble() * random.Next(10, 1000),
                    TransactionDateTime = DateTime.UtcNow.AddSeconds(random.Next(0, 4320000) * -1),
                    Reason = StringUtils.GetRandomFriendlyString(5),
                    ReceiverId = userNames[random.Next(0, userNames.Count)],
                    SenderId = userNames[random.Next(0, userNames.Count)]
                };
                _context.Transactions.Add(transactionTable);
            }

            for(int i = 0; i < 6; i++)
            {
                var electricity = userNames.FirstOrDefault(t => t.Contains("electricity"));
                var water = userNames.FirstOrDefault(t => t.Contains("water"));
                var internet = userNames.FirstOrDefault(t => t.Contains("internet"));
                var gas = userNames.FirstOrDefault(t => t.Contains("gas"));
                var groceries = userNames.FirstOrDefault(t => t.Contains("groceries"));

                _context.Transactions.Add(new TransactionDBModel 
                {
                    SenderId = electricity,
                });
            }

            _context.SaveChanges();
        }

        public void GiveMoneyToAll(double amount = 10000)
        {
            List<string> userNames = _context.UserData
                .Select(x => x.UserName)
                .ToList();

            GiveMoney(userNames, amount);
        }

        public void GiveMoney(List<string> userNames, double amount = 10000)
        {
            List<TransactionDBModel> transactions = new List<TransactionDBModel>();

            foreach(var user in userNames)
            {
                TransactionDBModel transactionDBModel = new TransactionDBModel
                {
                    Amount = amount,
                    TransactionDateTime = DateTime.UtcNow,
                    Reason = "top up",
                    ReceiverId = user,
                    SenderId = "nagarik-bank"
                };

                transactions.Add(transactionDBModel);
            }

            _context.Transactions.AddRange(transactions);

            _context.SaveChanges();
        }

        public void Create(IApplicationBuilder app)
        {
            const int maxAttempts = 30;
            const int delayMilliseconds = 2000;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    _logger.Info($"Creating database (attempt {attempt}/{maxAttempts})");
                    _context.Database.EnsureCreated();

                    // EnsureCreated does nothing if the database already exists, even
                    // when a previous, interrupted start left it without tables.
                    if (!SchemaIsUsable())
                    {
                        _logger.Warn("Database exists but the schema is incomplete. Recreating it.");
                        _context.Database.EnsureDeleted();
                        _context.Database.EnsureCreated();
                    }

                    _logger.Info("Database created");
                    return;
                }
                catch (Exception ex)
                {
                    if (attempt == maxAttempts)
                    {
                        _logger.Error(ex, "Database is not available");
                        return;
                    }

                    _logger.Warn($"Database is not ready yet ({ex.Message}). Retrying in {delayMilliseconds / 1000}s.");
                    System.Threading.Thread.Sleep(delayMilliseconds);
                }
            }
        }

        private bool SchemaIsUsable()
        {
            try
            {
                _context.UserData.Any();
                _context.Sessions.Any();
                _context.Transactions.Any();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
