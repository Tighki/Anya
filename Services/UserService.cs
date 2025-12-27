using System.Linq;
using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagementSystem.Services
{
    public class UserService
    {
        public User? Authenticate(string login, string password)
        {
            using var context = new ApplicationDbContext();
            return context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Login == login && u.Password == password);
        }

        public bool UserExists(string login)
        {
            using var context = new ApplicationDbContext();
            return context.Users.Any(u => u.Login == login);
        }

        public void RegisterUser(string login, string password, int roleId)
        {
            using var context = new ApplicationDbContext();
            context.Users.Add(new User
            {
                Login = login,
                Password = password,
                RoleId = roleId,
                FailedAttempts = 0
            });
            context.SaveChanges();
        }

        public List<User> GetAllUsers()
        {
            using var context = new ApplicationDbContext();
            return context.Users.Include(u => u.Role).ToList();
        }

        public void UpdateUserRole(int userId, int roleId)
        {
            using var context = new ApplicationDbContext();
            var user = context.Users.Find(userId);
            if (user != null)
            {
                user.RoleId = roleId;
                context.SaveChanges();
            }
        }

        public void DeleteUser(int userId)
        {
            using var context = new ApplicationDbContext();
            var user = context.Users.Find(userId);
            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }

        public void IncrementFailedAttempts(int userId)
        {
            using var context = new ApplicationDbContext();
            var user = context.Users.Find(userId);
            if (user != null)
            {
                user.FailedAttempts++;
                if (user.FailedAttempts >= 3)
                {
                    var blockedRole = context.Roles.FirstOrDefault(r => r.Name == "blocked");
                    if (blockedRole != null)
                    {
                        user.RoleId = blockedRole.Id;
                    }
                }
                context.SaveChanges();
            }
        }

        public void ResetFailedAttempts(int userId)
        {
            using var context = new ApplicationDbContext();
            var user = context.Users.Find(userId);
            if (user != null)
            {
                user.FailedAttempts = 0;
                context.SaveChanges();
            }
        }

        public void UnblockUser(int userId)
        {
            using var context = new ApplicationDbContext();
            var user = context.Users.Find(userId);
            if (user != null)
            {
                var userRole = context.Roles.FirstOrDefault(r => r.Name == "Пользователь");
                if (userRole != null)
                {
                    user.RoleId = userRole.Id;
                    user.FailedAttempts = 0;
                }
                context.SaveChanges();
            }
        }

        public void UpdateUser(User user)
        {
            using var context = new ApplicationDbContext();
            context.Users.Update(user);
            context.SaveChanges();
        }
    }
}

