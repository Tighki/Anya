using System.Windows;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.Views
{
    public partial class UserView : Window
    {
        public UserView(User user)
        {
            InitializeComponent();
            DataContext = new UserViewModel(user);
        }
    }
}

