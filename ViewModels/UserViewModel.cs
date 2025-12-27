using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Data;

namespace ProjectManagementSystem.ViewModels
{
    public class UserViewModel : BaseViewModel
    {
        private readonly ProjectService _projectService;
        private readonly TaskService _taskService;
        private ObservableCollection<object> _queryResults = new();
        private string _selectedQuery = string.Empty;

        public ObservableCollection<object> QueryResults
        {
            get => _queryResults;
            set { _queryResults = value; OnPropertyChanged(); }
        }

        public string SelectedQuery
        {
            get => _selectedQuery;
            set { _selectedQuery = value; OnPropertyChanged(); }
        }

        public List<string> AvailableQueries { get; } = new()
        {
            "Все проекты",
            "Все задачи",
            "Проекты со статусом 'В работе'",
            "Задачи с высоким приоритетом",
            "Проекты с количеством задач",
            "Задачи по проектам",
            "Проекты, отсортированные по дате начала",
            "Задачи, отсортированные по приоритету",
            "Проекты без задач",
            "Средний приоритет задач по проектам"
        };

        public ICommand ExecuteQueryCommand { get; }
        public ICommand LogoutCommand { get; }

        public UserViewModel(User currentUser)
        {
            _projectService = new ProjectService();
            _taskService = new TaskService();
            ExecuteQueryCommand = new RelayCommand(_ => ExecuteQuery());
            LogoutCommand = new RelayCommand(_ => Logout());
        }

        private void ExecuteQuery()
        {
            if (string.IsNullOrEmpty(SelectedQuery))
            {
                MessageBox.Show("Выберите запрос", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var context = new ApplicationDbContext();

            QueryResults = SelectedQuery switch
            {
                "Все проекты" => new ObservableCollection<object>(context.Projects.ToList()),
                "Все задачи" => new ObservableCollection<object>(context.Tasks.Include(t => t.Project).ToList()),
                "Проекты со статусом 'В работе'" => new ObservableCollection<object>(context.Projects.Where(p => p.Status == "В работе").ToList()),
                "Задачи с высоким приоритетом" => new ObservableCollection<object>(context.Tasks.Where(t => t.Priority >= 8).Include(t => t.Project).ToList()),
                "Проекты с количеством задач" => new ObservableCollection<object>(context.Projects.Select(p => new { p.Name, TaskCount = p.Tasks.Count }).ToList()),
                "Задачи по проектам" => new ObservableCollection<object>(context.Tasks.GroupBy(t => t.Project!.Name).Select(g => new { Project = g.Key, TaskCount = g.Count() }).ToList()),
                "Проекты, отсортированные по дате начала" => new ObservableCollection<object>(context.Projects.OrderBy(p => p.StartDate).ToList()),
                "Задачи, отсортированные по приоритету" => new ObservableCollection<object>(context.Tasks.OrderByDescending(t => t.Priority).Include(t => t.Project).ToList()),
                "Проекты без задач" => new ObservableCollection<object>(context.Projects.Where(p => !p.Tasks.Any()).ToList()),
                "Средний приоритет задач по проектам" => new ObservableCollection<object>(context.Projects.Select(p => new { p.Name, AvgPriority = p.Tasks.Any() ? p.Tasks.Average(t => t.Priority) : 0 }).ToList()),
                _ => new ObservableCollection<object>()
            };
        }

        private void Logout()
        {
            var loginWindow = new Views.LoginView();
            loginWindow.Show();
            Application.Current.MainWindow?.Close();
            Application.Current.MainWindow = loginWindow;
        }
    }
}

