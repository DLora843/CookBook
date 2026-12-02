
using Microsoft.AspNetCore.Identity;

namespace CookBook.Web.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager =
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                "User",
                "Administrator"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedAdministratorAsync(
            IServiceProvider serviceProvider)
        {
            var userManager =
                serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            var user = await userManager.FindByEmailAsync(
                "elenim98@gmail.com");

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Администраторският акаунт не е намерен.");
            }

            if (!await userManager.IsInRoleAsync(user, "Administrator"))
            {
                var result = await userManager.AddToRoleAsync(
                    user, "Administrator");

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}
