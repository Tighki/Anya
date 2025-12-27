using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagementSystem.Services
{
    public class ProjectService
    {
        public List<Project> GetAllProjects()
        {
            using var context = new ApplicationDbContext();
            return context.Projects.Include(p => p.Tasks).ToList();
        }

        public void AddProject(Project project)
        {
            using var context = new ApplicationDbContext();
            context.Projects.Add(project);
            context.SaveChanges();
        }

        public void UpdateProject(Project project)
        {
            using var context = new ApplicationDbContext();
            context.Projects.Update(project);
            context.SaveChanges();
        }

        public void DeleteProject(int projectId)
        {
            using var context = new ApplicationDbContext();
            var project = context.Projects.Find(projectId);
            if (project != null)
            {
                context.Projects.Remove(project);
                context.SaveChanges();
            }
        }
    }
}

