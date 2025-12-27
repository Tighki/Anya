using System;
using System.Linq;
using System.Windows;
using ProjectManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagementSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            using var context = new ApplicationDbContext();
            context.Database.EnsureCreated();
            SeedData(context);
        }

        private void SeedData(ApplicationDbContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Models.Role { Name = "Администратор" },
                    new Models.Role { Name = "Модератор" },
                    new Models.Role { Name = "Пользователь" },
                    new Models.Role { Name = "blocked" }
                );
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                var adminRole = context.Roles.First(r => r.Name == "Администратор");
                context.Users.Add(new Models.User
                {
                    Login = "admin",
                    Password = "admin123",
                    RoleId = adminRole.Id,
                    FailedAttempts = 0
                });
                context.SaveChanges();
            }

            if (!context.Projects.Any())
            {
                context.Projects.Add(new Models.Project
                {
                    Name = "Пример проекта",
                    Description = "Описание примера проекта",
                    StartDate = DateTime.Now,
                    Status = "В работе"
                });
                context.SaveChanges();
            }
        }
    }
}

