using GymManagment.Entites.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagment.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static class IdentitySeedingData
        {
            public static async Task SeedIdentityAsync(
                UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager,
                ILogger logger)
            {
                if (!roleManager.Roles.Any())
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!userManager.Users.Any())
                {
                    var superAdmin = new ApplicationUser
                    {
                        FirstName = "Osama",
                        LastName = "Sobhi",
                        UserName = "OsamaSobhi",
                        Email = "osama00175565@gmail.com",
                        PhoneNumber = "01020592912"
                    };

                    var admin = new ApplicationUser
                    {
                        FirstName = "Alaa",
                        LastName = "kamal",
                        UserName = "AlaaKamal",
                        Email = "Alaa001755@gmail.com",
                        PhoneNumber = "01020592913"
                    };

                    var admin02 = new ApplicationUser
                    {
                        FirstName = "Mariam",
                        LastName = "Shindy",
                        UserName = "MariamShindy",
                        Email = "Mariam.shindy411@gmail.com",
                        PhoneNumber = "01014151850"
                    };

                    var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                    var result01 = await userManager.CreateAsync(admin, "P@ssw0rd");
                    if (result01.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");

                    var result02 = await userManager.CreateAsync(admin02, "P@ssw0rd");
                    if (result02.Succeeded)
                        await userManager.AddToRoleAsync(admin02, "Admin");

                    logger.LogInformation("Users seeded successfully");
                }
            }
        }
    }
}