using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly UserService _userService;
        private readonly RoleService _roleService;
        private ObservableCollection<User> _users = new();
        private User? _selectedUser;
        private Role? _selectedRole;

        public ObservableCollection<User> Users
        {
            get => _users;
            set { _users = value; OnPropertyChanged(); }
        }

        public User? SelectedUser
        {
            get => _selectedUser;
            set { _selectedUser = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Role> Roles { get; set; } = new();
        public Role? SelectedRole
        {
            get => _selectedRole;
            set { _selectedRole = value; OnPropertyChanged(); }
        }

        public ICommand LoadUsersCommand { get; }
        public ICommand AssignRoleCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand AddUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand LogoutCommand { get; }

        public AdminViewModel(User currentUser)
        {
            _userService = new UserService();
            _roleService = new RoleService();
            
            LoadUsersCommand = new RelayCommand(_ => LoadUsers());
            AssignRoleCommand = new RelayCommand(_ => AssignRole());
            DeleteUserCommand = new RelayCommand(_ => DeleteUser());
            AddUserCommand = new RelayCommand(_ => AddUser());
            EditUserCommand = new RelayCommand(_ => EditUser());
            LogoutCommand = new RelayCommand(_ => Logout());

            LoadRoles();
            LoadUsers();
        }

        private void LoadUsers()
        {
            Users = new ObservableCollection<User>(_userService.GetAllUsers());
        }

        private void LoadRoles()
        {
            Roles = new ObservableCollection<Role>(_roleService.GetAllRoles().Where(r => r.Name != "blocked"));
        }

        private void AssignRole()
        {
            if (SelectedUser == null || SelectedRole == null)
            {
                MessageBox.Show("Выберите пользователя и роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _userService.UpdateUserRole(SelectedUser.Id, SelectedRole.Id);
            LoadUsers();
            MessageBox.Show("Роль успешно изменена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteUser()
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этого пользователя?", "Подтверждение", 
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _userService.DeleteUser(SelectedUser.Id);
                LoadUsers();
                MessageBox.Show("Пользователь удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddUser()
        {
            var registerWindow = new Views.RegisterView();
            if (registerWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void EditUser()
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editWindow = new Views.EditUserView(SelectedUser);
            if (editWindow.ShowDialog() == true)
            {
                LoadUsers();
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

