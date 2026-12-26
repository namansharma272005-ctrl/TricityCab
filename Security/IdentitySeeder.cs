
using Microsoft.AspNetCore.Identity;
using TricityCab.Models;

namespace TricityCab.Security
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Create roles if they do not exist
            string[] roles =
            {
                AppRoles.Customer,
                AppRoles.Owner
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }

            // Read owner credentials from configuration
            string? email = configuration["OwnerAccount:Email"];
            string? password = configuration["OwnerAccount:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Owner account credentials are missing. " +
                    "Configure OwnerAccount:Email and OwnerAccount:Password.");
            }

            // Find existing owner account
            var owner = await userManager.FindByEmailAsync(email);

            if (owner == null)
            {
                owner = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "TricityCab Owner",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    owner, password);

                if (!result.Succeeded)
                {
                    string errors = string.Join(
                        "; ",
                        result.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        "Owner account creation failed: " + errors);
                }
            }

            // Ensure this account has the Owner role
            if (!await userManager.IsInRoleAsync(
                owner, AppRoles.Owner))
            {
                await userManager.AddToRoleAsync(
                    owner, AppRoles.Owner);
            }
        }
    }
}
