using System;
using System.Linq;
using System.Windows;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;
using Task = ProjectManagementSystem.Models.Task;

namespace ProjectManagementSystem.Views
{
    public partial class EditTaskView : Window
    {
        private readonly Task? _task;
        private readonly TaskService _taskService;
        private readonly ProjectService _projectService;

        public new string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Priority { get; set; } = 5;
        public DateTime? DueDate { get; set; }
        public System.Collections.Generic.List<Project> Projects { get; set; }
        public Project? SelectedProject { get; set; }

        public EditTaskView(Task? task = null)
        {
            InitializeComponent();
            _task = task;
            _taskService = new TaskService();
            _projectService = new ProjectService();

            Projects = _projectService.GetAllProjects().ToList();

            if (_task != null)
            {
                Title = _task.Title;
                Description = _task.Description;
                Status = _task.Status;
                Priority = _task.Priority;
                DueDate = _task.DueDate;
                SelectedProject = Projects.FirstOrDefault(p => p.Id == _task.ProjectId);
            }

            DataContext = this;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                MessageBox.Show("Введите название задачи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedProject == null)
            {
                MessageBox.Show("Выберите проект", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_task == null)
            {
                var newTask = new Task
                {
                    Title = Title,
                    Description = Description,
                    Status = Status,
                    Priority = Priority,
                    DueDate = DueDate,
                    ProjectId = SelectedProject.Id,
                    CreatedDate = DateTime.Now
                };
                _taskService.AddTask(newTask);
            }
            else
            {
                _task.Title = Title;
                _task.Description = Description;
                _task.Status = Status;
                _task.Priority = Priority;
                _task.DueDate = DueDate;
                _task.ProjectId = SelectedProject.Id;
                _taskService.UpdateTask(_task);
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

