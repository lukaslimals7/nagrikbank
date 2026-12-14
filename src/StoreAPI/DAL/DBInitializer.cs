using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StoreAPI.DAL.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StoreAPI.DAL
{
    public static class DBInitializer
    {
        public static void CreateDatabase(this IApplicationBuilder app)
        {
            StoreContext context;

            using (var scope = app.ApplicationServices.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    context = services.GetRequiredService<StoreContext>();

                    context.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    ILoggerFactory loggerFactory = services.GetRequiredService<ILoggerFactory>();
                    ILogger logger = loggerFactory.CreateLogger(typeof(DBInitializer));

                    logger.LogError(ex, "An error occurred while seeding the database.");
                    return;
                }
            }
        }

        public static void InitializeDatabase(this IApplicationBuilder app)
        {
            StoreContext context;

            using (var scope = app.ApplicationServices.CreateScope())
            {
                var services = scope.ServiceProvider;


                ILoggerFactory loggerFactory = services.GetRequiredService<ILoggerFactory>();
                ILogger logger = loggerFactory.CreateLogger(typeof(DBInitializer));

                try
                {
                    context = services.GetRequiredService<StoreContext>();

                    context.Database.EnsureCreated();

                    if (context.StoreItems.Any())
                    {
                        logger.LogInformation($"Database is not empty");
                        return;   // DB has been seeded
                    }

                    logger.LogInformation($"Seeding store database");

                    string[] descriptions = new string[]
                    {
                        "Monthly monitoring and alerts for unusual activity on your credit card.",
                        "Three months of credit card fraud monitoring and transaction alerts.",
                        "A full year of credit card fraud monitoring and priority support.",
                        "Cover for unexpected medical and travel costs on your next trip.",
                        "Three months of travel insurance for personal and business trips.",
                        "Annual travel insurance with coverage for medical and baggage claims.",
                        "One day of secure storage for documents and valuables at a branch.",
                        "One week of secure storage for documents and valuables at a branch.",
                        "One month of secure storage for documents and valuables at a branch.",
                        "Three months of secure storage for documents and valuables at a branch.",
                        "Twelve months of secure storage for documents and valuables at a branch.",
                        "A premium card with higher limits and included travel benefits.",
                        "A widely accepted card for everyday purchases at home and abroad.",
                        "A reloadable card for budgeting, gifts, and online purchases.",
                        "Make a donation to a community partner through your nagarik-bank account."
                    };

                    string[] itemNames = new string[]
                    {
                        "Credit card fraud protection - 1 month",
                        "Credit card fraud protection - 3 months",
                        "Credit card fraud protection - 12 months",
                        "Travel insurance - 1 month",
                        "Travel insurance - 3 months",
                        "Travel insurance - 12 months",
                        "Safe deposit box - 1 day",
                        "Safe deposit box - 1 week",
                        "Safe deposit box - 1 month",
                        "Safe deposit box - 3 months",
                        "Safe deposit box - 12 months",
                        "Platinum card",
                        "Mastercard",
                        "Prepaid card",
                        "Charitable donation"
                    };

                    Random r = new Random();
                    for (int i = 0; i < 15; i++)
                    {
                        context.StoreItems.Add(new StoreItemTable
                        {
                            Name = itemNames[i],
                            Description = descriptions[i],
                            Price = r.Next(10, 150),
                            Installments = r.Next(1, 24)
                        });
                    }

                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while seeding the database.");
                    return;
                }
            }
        }
    }
}
