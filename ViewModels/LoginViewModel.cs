using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.Views;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly UserService _userService;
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

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel()
        {
            _userService = new UserService();
            LoginCommand = new RelayCommand(ExecuteLogin);
            RegisterCommand = new RelayCommand(ExecuteRegister);
        }

        private void ExecuteLogin(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(Login))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (parameter is System.Windows.Controls.PasswordBox passwordBox)
            {
                Password = passwordBox.Password;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = _userService.Authenticate(Login, Password);
            
            if (user == null)
            {
                var userByLogin = _userService.GetAllUsers().FirstOrDefault(u => u.Login == Login);
                if (userByLogin != null)
                {
                    _userService.IncrementFailedAttempts(userByLogin.Id);
                }
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (user.Role?.Name == "blocked")
            {
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            var captchaWindow = new CaptchaView(user);
            if (captchaWindow.ShowDialog() == true)
            {
                // Сбрасываем счетчик только после успешной капчи
                _userService.ResetFailedAttempts(user.Id);
                OpenUserWindow(user);
            }
        }

        private void ExecuteRegister(object? parameter)
        {
            var registerWindow = new RegisterView();
            registerWindow.ShowDialog();
        }

        private void OpenUserWindow(User user)
        {
            Window? window = user.Role?.Name switch
            {
                "Администратор" => new AdminView(user),
                "Модератор" => new ModeratorView(user),
                "Пользователь" => new UserView(user),
                _ => null
            };

            window?.Show();
            Application.Current.MainWindow?.Close();
            Application.Current.MainWindow = window;
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);
    }
}

