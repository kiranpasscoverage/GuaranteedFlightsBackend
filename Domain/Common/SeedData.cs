using Domain.FlightDb;
using Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Common
{
    public static class SeedData
    {
        public static async Task EnsureSeedData(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<FlightDbContext>();
            var userManager = services.GetRequiredService<UserManager<User>>();
            var roleManager = services.GetRequiredService<RoleManager<Role>>();


            //context.Database.Migrate();
       
            // Seed roles
            List<Role> roles = 
                [
                    new Role { Name = "Admin" },
                    new Role { Name = "Supervisor" },
                    new Role { Name = "Traveler" }
                ];

            foreach (Role role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name))
                {
                    await roleManager.CreateAsync(role);
                }
            }

            // Seed default user
            var defaultUser = new User
            {
                UserName = "admin",
                FirstName = "guaranteed flights",
                LastName = "admin",
                Gender = "Male",
                MobileNumber = "",
                Telephone = "",
                Email = "mpapio@passcoverage.com",
                EmailConfirmed = true
            };


            if (await userManager.FindByEmailAsync(defaultUser.Email) == null)
            {
                await userManager.CreateAsync(defaultUser, "&eV1EU@dcbL0");
                await userManager.AddToRoleAsync(defaultUser, "Admin");
            }



            // Seed ConfigTaxes
            var configTaxExists = await context.ConfigTaxes
                .AnyAsync(ct => ct.ConfigName == "Platform Fees");

            if (!configTaxExists)
            {
                var configTax = new ConfigTax
                {
                    Id = Guid.NewGuid(),
                    ConfigName = "Platform Fees",
                    ConfigValue = 5.00m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                context.ConfigTaxes.Add(configTax);
                await context.SaveChangesAsync();
            }
        }
    }
}
