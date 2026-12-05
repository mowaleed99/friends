using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Friends.Services;
using Friends.Views;

namespace Friends
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateDbStatus();
            NavigateTo("Dashboard");
        }

        private void UpdateDbStatus()
        {
            bool connected = DatabaseService.TestConnection(out _);
            TxtDbStatus.SetResourceReference(TextBlock.TextProperty, connected ? "StatusConnected" : "StatusDemo");
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                NavigateTo(tag);
            }
        }

        private void NavigateTo(string page)
        {
            MainContent.Content = page switch
            {
                "Dashboard" => new DashboardView(),
                "Sales" => new SalesView(),
                "Inventory" => new InventoryView(),
                "Suppliers" => new SuppliersView(),
                "Customers" => new CustomersView(),
                "Repairs" => new RepairsView(),
                "HR" => new HRView(),
                "Contracts" => new ContractsView(),
                "Expenses" => new ExpensesView(),
                "Accounts" => new AccountsView(),
                "Capital" => new CapitalView(),
                "Reports" => new ReportsView(),
                "Settings" => new SettingsView(),
                _ => new DashboardView()
            };
        }

        private void BtnToggleLang_Click(object sender, RoutedEventArgs e)
        {
            LocalizationService.ToggleLanguage();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.F1: NavigateTo("Dashboard"); e.Handled = true; break;
                case Key.F2: NavigateTo("Sales"); e.Handled = true; break;
                case Key.F3: NavigateTo("Inventory"); e.Handled = true; break;
                case Key.F4: NavigateTo("Suppliers"); e.Handled = true; break;
                case Key.F5: NavigateTo("Customers"); e.Handled = true; break;
                case Key.F6: NavigateTo("Repairs"); e.Handled = true; break;
                case Key.F7: NavigateTo("Expenses"); e.Handled = true; break;
                case Key.F8: NavigateTo("Accounts"); e.Handled = true; break;
                case Key.F9: NavigateTo("Reports"); e.Handled = true; break;
            }
        }
    }
}
