using Microsoft.AspNetCore.Identity;
using SportsGym.Models;
using System.Threading.Tasks;

namespace SportsGym.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Создание ролей, если они отсутствуют
            string[] roleNames = { "Admin", "Manager", "Trainer", "Client" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Создание администратора, если его нет
            var adminEmail = "admin@gym.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Главный Администратор",
                    DateOfBirth = new DateTime(1980, 1, 1),
                    Gender = "Male",
                    PhoneNumber = "+70000000000",
                    EmailConfirmed = true 
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Не удалось создать администратора: {errors}");
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }



            var managerEmail = "manager@gym.com";
            var managerUser = await userManager.FindByEmailAsync(managerEmail);
            if (managerUser == null)
            {
                managerUser = new ApplicationUser
                {
                    UserName = managerEmail,
                    Email = managerEmail,
                    FullName = "Менеджер Зала",
                    DateOfBirth = new DateTime(1990, 5, 15),
                    Gender = "Female",
                    PhoneNumber = "+70000000001",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(managerUser, "Manager123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(managerUser, "Manager");
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(managerUser, "Manager"))
                {
                    await userManager.AddToRoleAsync(managerUser, "Manager");
                }
            }

            // 4. Создание нескольких залов
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            if (!context.GymHalls.Any())
            {
                context.GymHalls.AddRange(
                    new GymHall { Name = "Тренажерный зал", Capacity = 20 },
                    new GymHall { Name = "Зал аэробики", Capacity = 15 },
                    new GymHall { Name = "Зал йоги", Capacity = 10 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}