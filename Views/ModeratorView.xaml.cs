using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.ViewModels;

namespace ProjectManagementSystem.Views
{
    public partial class ModeratorView : Window
    {
        public ModeratorView(User user)
        {
            InitializeComponent();
            var vm = new ModeratorViewModel(user);
            DataContext = vm;
            
            vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(vm.SelectedTable) || 
                    e.PropertyName == nameof(vm.Projects) || 
                    e.PropertyName == nameof(vm.Tasks))
                {
                    UpdateDataGrid();
                }
            };
            
            Loaded += (s, e) => UpdateDataGrid();
        }

        private void ComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }

        private void UpdateDataGrid()
        {
            var vm = DataContext as ModeratorViewModel;
            if (vm == null) return;

            if (vm.SelectedTable == "Projects")
            {
                DataGrid.ItemsSource = vm.Projects;
            }
            else if (vm.SelectedTable == "Tasks")
            {
                DataGrid.ItemsSource = vm.Tasks;
            }
        }
    }
}

