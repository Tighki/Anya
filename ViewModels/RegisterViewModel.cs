using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly UserService _userService;
        private readonly RoleService _roleService;
        private string _login = string.Empty;
        private string _password = string.Empty;

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            _userService = new UserService();
            _roleService = new RoleService();
            RegisterCommand = new RelayCommand(ExecuteRegister);
        }

        private void ExecuteRegister(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_userService.UserExists(Login))
            {
                MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var userRole = _roleService.GetAllRoles().FirstOrDefault(r => r.Name == "Пользователь");
            if (userRole != null)
            {
                _userService.RegisterUser(Login, Password, userRole.Id);
                MessageBox.Show("Регистрация успешна", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                
                if (parameter is Window window)
                {
                    window.DialogResult = true;
                    window.Close();
                }
            }
        }
    }
}

