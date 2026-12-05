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
            if ((page == "Accounts" || page == "Capital" || page == "HR" || page == "Reports" || page == "Settings") && !SettingsService.IsAdminUnlocked)
            {
                if (!PromptAdminPassword()) return;
            }

            MainContent.Content = page switch
            {
                "Dashboard" => new DashboardView(),
                "Sales" => new SalesView(),
                "Quotations" => new QuotationView(),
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

        private static bool PromptAdminPassword()
        {
            var win = new Window
            {
                Title = "صلاحيات المدير (Admin)",
                Width = 320,
                Height = 165,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                FlowDirection = FlowDirection.RightToLeft
            };
            var sp = new StackPanel { Margin = new Thickness(16) };
            sp.Children.Add(new TextBlock { Text = "أدخل كلمة مرور المدير (الافتراضي: 1234):", Margin = new Thickness(0, 0, 0, 8) });
            var pb = new PasswordBox { Padding = new Thickness(6), Margin = new Thickness(0, 0, 0, 12) };
            var btn = new Button { Content = "دخول", Padding = new Thickness(12, 6, 12, 6), IsDefault = true };
            bool ok = false;
            btn.Click += (_, _) =>
            {
                if (pb.Password == SettingsService.AdminPassword)
                {
                    SettingsService.IsAdminUnlocked = true;
                    ok = true;
                    win.Close();
                }
                else
                {
                    MessageBox.Show("كلمة المرور غير صحيحة!", "Friends", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
            sp.Children.Add(pb);
            sp.Children.Add(btn);
            win.Content = sp;
            pb.Focus();
            win.ShowDialog();
            return ok;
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
                case Key.F10: NavigateTo("Capital"); e.Handled = true; break;
                case Key.F11: NavigateTo("Settings"); e.Handled = true; break;
            }
        }
    }
}
