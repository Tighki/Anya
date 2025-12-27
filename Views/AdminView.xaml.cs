using System.Windows;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.Views
{
    public partial class AdminView : Window
    {
        public AdminView(User user)
        {
            InitializeComponent();
            DataContext = new AdminViewModel(user);
        }
    }
}

