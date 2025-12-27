using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.ViewModels;
using Task = ProjectManagementSystem.Models.Task;

namespace ProjectManagementSystem.ViewModels
{
    public class ModeratorViewModel : BaseViewModel
    {
        private readonly ProjectService _projectService;
        private readonly TaskService _taskService;
        private ObservableCollection<Project> _projects = new();
        private ObservableCollection<Task> _tasks = new();
        private string _selectedTable = "Projects";
        private object? _selectedItem;

        public ObservableCollection<Project> Projects
        {
            get => _projects;
            set { _projects = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Task> Tasks
        {
            get => _tasks;
            set { _tasks = value; OnPropertyChanged(); }
        }

        public string SelectedTable
        {
            get => _selectedTable;
            set { _selectedTable = value; OnPropertyChanged(); LoadData(); }
        }

        public object? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(); }
        }

        public List<string> AvailableTables { get; } = new() { "Projects", "Tasks" };

        public ICommand LoadDataCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand LogoutCommand { get; }

        public ModeratorViewModel(User currentUser)
        {
            _projectService = new ProjectService();
            _taskService = new TaskService();
            
            LoadDataCommand = new RelayCommand(_ => LoadData());
            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit());
            DeleteCommand = new RelayCommand(_ => Delete());
            LogoutCommand = new RelayCommand(_ => Logout());

            LoadData();
        }

        private void LoadData()
        {
            if (SelectedTable == "Projects")
            {
                Projects = new ObservableCollection<Project>(_projectService.GetAllProjects());
            }
            else if (SelectedTable == "Tasks")
            {
                Tasks = new ObservableCollection<Task>(_taskService.GetAllTasks());
            }
        }

        private void Add()
        {
            if (SelectedTable == "Projects")
            {
                var window = new Views.EditProjectView();
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else if (SelectedTable == "Tasks")
            {
                var window = new Views.EditTaskView();
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void Edit()
        {
            if (SelectedItem == null)
            {
                MessageBox.Show("Выберите элемент для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedTable == "Projects" && SelectedItem is Project project)
            {
                var window = new Views.EditProjectView(project);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else if (SelectedTable == "Tasks" && SelectedItem is Task task)
            {
                var window = new Views.EditTaskView(task);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void Delete()
        {
            if (SelectedItem == null)
            {
                MessageBox.Show("Выберите элемент для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот элемент?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (SelectedTable == "Projects" && SelectedItem is Project project)
                {
                    _projectService.DeleteProject(project.Id);
                }
                else if (SelectedTable == "Tasks" && SelectedItem is Task task)
                {
                    _taskService.DeleteTask(task.Id);
                }
                LoadData();
                MessageBox.Show("Элемент удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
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

