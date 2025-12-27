using System.Windows;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.Views
{
    public partial class RegisterView : Window
    {
        public RegisterView()
        {
            InitializeComponent();
            DataContext = new RegisterViewModel();
            PasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is RegisterViewModel vm)
                {
                    vm.Password = PasswordBox.Password;
                }
            };
        }
    }
}

