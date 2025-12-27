using System.Linq;
using System.Windows;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.Views
{
    public partial class EditUserView : Window
    {
        private readonly User _user;
        private readonly UserService _userService;
        private readonly RoleService _roleService;

        public string Login { get; set; }
        public string Password { get; set; }
        public System.Collections.Generic.List<Role> Roles { get; set; }
        public Role? SelectedRole { get; set; }

        public EditUserView(User user)
        {
            InitializeComponent();
            _user = user;
            _userService = new UserService();
            _roleService = new RoleService();

            Login = _user.Login;
            Password = _user.Password;
            Roles = _roleService.GetAllRoles().ToList();
            SelectedRole = Roles.FirstOrDefault(r => r.Id == _user.RoleId);

            DataContext = this;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Login))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedRole == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var password = PasswordBox.Password;
            _user.Login = Login;
            if (!string.IsNullOrWhiteSpace(password))
            {
                _user.Password = password;
            }
            _user.RoleId = SelectedRole.Id;

            _userService.UpdateUser(_user);
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void UnblockButton_Click(object sender, RoutedEventArgs e)
        {
            _userService.UnblockUser(_user.Id);
            MessageBox.Show("Пользователь разблокирован", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
    }
}

