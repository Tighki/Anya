using System;
using System.Windows;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;

namespace ProjectManagementSystem.Views
{
    public partial class EditProjectView : Window
    {
        private readonly Project? _project;
        private readonly ProjectService _projectService;

        public new string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public EditProjectView(Project? project = null)
        {
            InitializeComponent();
            _project = project;
            _projectService = new ProjectService();

            if (_project != null)
            {
                Name = _project.Name;
                Description = _project.Description;
                Status = _project.Status;
                StartDate = _project.StartDate;
                EndDate = _project.EndDate;
            }
            else
            {
                StartDate = DateTime.Now;
            }

            DataContext = this;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Введите название проекта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_project == null)
            {
                var newProject = new Project
                {
                    Name = Name,
                    Description = Description,
                    Status = Status,
                    StartDate = StartDate,
                    EndDate = EndDate
                };
                _projectService.AddProject(newProject);
            }
            else
            {
                _project.Name = Name;
                _project.Description = Description;
                _project.Status = Status;
                _project.StartDate = StartDate;
                _project.EndDate = EndDate;
                _projectService.UpdateProject(_project);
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

