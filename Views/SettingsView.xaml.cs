using System.Collections.Generic;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using Friends.Services;

namespace Friends.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
            TxtDbPath.Text = DatabaseService.DatabasePath;
            ChkVat.IsChecked = SettingsService.IsVatEnabled;
            TxtShopName.Text = SettingsService.ShopName;
            TxtShopCR.Text = SettingsService.ShopCR;
            TxtShopPhone.Text = SettingsService.ShopPhone;
            TxtShopAddress.Text = SettingsService.ShopAddress;
            LoadPrinters();
        }

        private void BtnSaveShopInfo_Click(object sender, RoutedEventArgs e)
        {
            SettingsService.ShopName = TxtShopName.Text.Trim();
            SettingsService.ShopCR = TxtShopCR.Text.Trim();
            SettingsService.ShopPhone = TxtShopPhone.Text.Trim();
            SettingsService.ShopAddress = TxtShopAddress.Text.Trim();
            MessageBox.Show("تم حفظ بيانات المحل بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnChangePass_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewAdminPass.Password))
            {
                MessageBox.Show("أدخل كلمة المرور الجديدة أولاً.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SettingsService.AdminPassword = TxtNewAdminPass.Password;
            TxtNewAdminPass.Clear();
            MessageBox.Show("تم تغيير كلمة مرور المدير بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LoadPrinters()
        {
            var printers = new List<string>();
            try
            {
                using var server = new LocalPrintServer();
                foreach (var q in server.GetPrintQueues())
                {
                    printers.Add(q.Name);
                }
            }
            catch { }

            CmbReceiptPrinter.ItemsSource = printers;
            CmbBarcodePrinter.ItemsSource = printers;
            CmbReportPrinter.ItemsSource = printers;

            if (!string.IsNullOrEmpty(SettingsService.ReceiptPrinter)) CmbReceiptPrinter.SelectedItem = SettingsService.ReceiptPrinter;
            if (!string.IsNullOrEmpty(SettingsService.BarcodePrinter)) CmbBarcodePrinter.SelectedItem = SettingsService.BarcodePrinter;
            if (!string.IsNullOrEmpty(SettingsService.ReportPrinter)) CmbReportPrinter.SelectedItem = SettingsService.ReportPrinter;
        }

        private void Printer_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            SettingsService.ReceiptPrinter = CmbReceiptPrinter.SelectedItem?.ToString() ?? string.Empty;
            SettingsService.BarcodePrinter = CmbBarcodePrinter.SelectedItem?.ToString() ?? string.Empty;
            SettingsService.ReportPrinter = CmbReportPrinter.SelectedItem?.ToString() ?? string.Empty;
        }

        private void ChkVat_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            SettingsService.IsVatEnabled = ChkVat.IsChecked == true;
        }

        private void BtnTestDb_Click(object sender, RoutedEventArgs e)
        {
            DatabaseService.TestConnection(out string msg);
            MessageBox.Show(msg, "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
