using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public class RoleService
    {
        public List<Role> GetAllRoles()
        {
            using var context = new ApplicationDbContext();
            return context.Roles.ToList();
        }
    }
}

