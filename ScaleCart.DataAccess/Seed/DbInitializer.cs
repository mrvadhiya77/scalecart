using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using ScaleCart.DataAccess.Data;
using ScaleCart.Models.Entities;
using ScaleCart.Models.Enums;

namespace ScaleCart.DataAccess.Seed;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        try
        {
            if (!await context.Database.CanConnectAsync())
            {
                logger.LogError(
                    "Cannot connect to MySQL. Check ConnectionStrings:DefaultConnection in appsettings.json " +
                    "and appsettings.Development.json (Development overrides the base file in Visual Studio).");
                return;
            }

            await context.Database.MigrateAsync();
        }
        catch (MySqlException ex) when (ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogCritical(ex,
                "Migration history is out of sync with existing tables (often after replacing the initial migration). " +
                "For hosted MySQL, run scripts/reset-hosted-database.sql in phpMyAdmin, then restart the site. " +
                "For local dev, drop/recreate the database or run: dotnet ef database update.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Database migration failed. Ensure MySQL is running, the database exists, and credentials are correct.");
            throw;
        }

        foreach (var role in UserRole.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await SeedAdminAsync(userManager);
        await SeedCategoriesAsync(context);
        await SeedCurrenciesAsync(context);
        await SeedCountriesAsync(context);
        await SeedUnitsAsync(context);
    }

    private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
    {
        const string adminEmail = "admin@scalecart.com";
        if (await userManager.FindByEmailAsync(adminEmail) is not null)
            return;

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "System",
            LastName = "Admin",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, "Admin@12345");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, UserRole.Admin);
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        context.Categories.AddRange(
            new Category { Name = "Electronics", Description = "Gadgets and devices" },
            new Category { Name = "Fashion", Description = "Clothing and accessories" },
            new Category { Name = "Home & Garden", Description = "Home essentials" },
            new Category { Name = "Sports", Description = "Sports and fitness" });

        await context.SaveChangesAsync();
    }

    private static async Task SeedCurrenciesAsync(ApplicationDbContext context)
    {
        if (await context.Currencies.AnyAsync())
            return;

        // INR is the base currency. Rates express "1 INR = rate <code>".
        context.Currencies.AddRange(
            new Currency { Code = "INR", Name = "Indian Rupee",        Symbol = "\u20B9", ExchangeRateToBase = 1m,        IsBase = true },
            new Currency { Code = "USD", Name = "US Dollar",           Symbol = "$",      ExchangeRateToBase = 0.012m },
            new Currency { Code = "EUR", Name = "Euro",                Symbol = "\u20AC", ExchangeRateToBase = 0.011m },
            new Currency { Code = "GBP", Name = "British Pound",       Symbol = "\u00A3", ExchangeRateToBase = 0.0095m },
            new Currency { Code = "AED", Name = "UAE Dirham",          Symbol = "AED",    ExchangeRateToBase = 0.044m },
            new Currency { Code = "AUD", Name = "Australian Dollar",   Symbol = "A$",     ExchangeRateToBase = 0.018m },
            new Currency { Code = "CAD", Name = "Canadian Dollar",     Symbol = "C$",     ExchangeRateToBase = 0.016m },
            new Currency { Code = "SGD", Name = "Singapore Dollar",    Symbol = "S$",     ExchangeRateToBase = 0.016m },
            new Currency { Code = "JPY", Name = "Japanese Yen",        Symbol = "\u00A5", ExchangeRateToBase = 1.83m });

        await context.SaveChangesAsync();
    }

    private static async Task SeedCountriesAsync(ApplicationDbContext context)
    {
        if (await context.Countries.AnyAsync())
            return;

        context.Countries.AddRange(
            new Country { Code = "IN", Name = "India",          CurrencyCode = "INR" },
            new Country { Code = "US", Name = "United States",  CurrencyCode = "USD" },
            new Country { Code = "GB", Name = "United Kingdom", CurrencyCode = "GBP" },
            new Country { Code = "DE", Name = "Germany",        CurrencyCode = "EUR" },
            new Country { Code = "FR", Name = "France",         CurrencyCode = "EUR" },
            new Country { Code = "AE", Name = "United Arab Emirates", CurrencyCode = "AED" },
            new Country { Code = "AU", Name = "Australia",      CurrencyCode = "AUD" },
            new Country { Code = "CA", Name = "Canada",         CurrencyCode = "CAD" },
            new Country { Code = "SG", Name = "Singapore",      CurrencyCode = "SGD" },
            new Country { Code = "JP", Name = "Japan",          CurrencyCode = "JPY" });

        await context.SaveChangesAsync();
    }

    private static async Task SeedUnitsAsync(ApplicationDbContext context)
    {
        if (await context.Units.AnyAsync())
            return;

        context.Units.AddRange(
            new Unit { Name = "Piece",       Symbol = "pc",  Description = "Single piece / unit" },
            new Unit { Name = "Pack",        Symbol = "pk",  Description = "Sold as a multi-pack" },
            new Unit { Name = "Box",         Symbol = "box", Description = "Sold per box" },
            new Unit { Name = "Dozen",       Symbol = "dz",  Description = "12 pieces" },
            new Unit { Name = "Kilogram",    Symbol = "kg",  Description = "Sold per kilogram" },
            new Unit { Name = "Gram",        Symbol = "g",   Description = "Sold per gram" },
            new Unit { Name = "Litre",       Symbol = "L",   Description = "Sold per litre" },
            new Unit { Name = "Millilitre",  Symbol = "ml",  Description = "Sold per millilitre" },
            new Unit { Name = "Metre",       Symbol = "m",   Description = "Sold per metre" });

        await context.SaveChangesAsync();
    }
}
