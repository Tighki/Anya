using System.Windows;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
            PasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is LoginViewModel vm)
                {
                    vm.Password = PasswordBox.Password;
                }
            };
            
            // Убеждаемся, что окно правильно отображается
            Loaded += (s, e) =>
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
            };
        }
    }
}

