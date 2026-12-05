using System.Windows;
using System.Windows.Controls;
using Friends.Services;

namespace Friends.Views
{
    public partial class AccountsView : UserControl
    {
        public AccountsView()
        {
            InitializeComponent();
            GridAccounts.ItemsSource = DatabaseService.GetAccounts();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            GridAccounts.ItemsSource = DatabaseService.GetAccounts();
        }
    }
}
