using ProjectManagementSystem.Data;
using ProjectManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Task = ProjectManagementSystem.Models.Task;

namespace ProjectManagementSystem.Services
{
    public class TaskService
    {
        public List<Task> GetAllTasks()
        {
            using var context = new ApplicationDbContext();
            return context.Tasks.Include(t => t.Project).ToList();
        }

        public void AddTask(Task task)
        {
            using var context = new ApplicationDbContext();
            context.Tasks.Add(task);
            context.SaveChanges();
        }

        public void UpdateTask(Task task)
        {
            using var context = new ApplicationDbContext();
            context.Tasks.Update(task);
            context.SaveChanges();
        }

        public void DeleteTask(int taskId)
        {
            using var context = new ApplicationDbContext();
            var task = context.Tasks.Find(taskId);
            if (task != null)
            {
                context.Tasks.Remove(task);
                context.SaveChanges();
            }
        }
    }
}

