using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Threading.Tasks;
using Talabat.Core.Entities.Identity;

namespace Talabat.Repository.Identity
{
    public class AppIdentityDbContextSeed
    {
        public static async Task SeedUsersAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!userManager.Users.Any())
            {
                var user = new AppUser()
                {
                    DisplayName = "Mohamed Dawood",
                    Email = "mboa990@gmail.com",
                    UserName = "Dawood9",
                    Address = new Address()
                    {
                        FirstName = "Mohamed",
                        LastName = "Ahmed",
                        Country = "Egypt",
                        City = "Sharqia",
                        Street = "Saad Za8lol"
                    }
                };

                var result = await userManager.CreateAsync(user, "Pa$$w0rd");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
        }
    }
}
