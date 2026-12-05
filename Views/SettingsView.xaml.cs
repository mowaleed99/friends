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
            LoadPrinters();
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
            SettingsService.ReceiptPrinter = CmbReceiptPrinter.SelectedItem?.ToString() ?? string.Empty;
            SettingsService.BarcodePrinter = CmbBarcodePrinter.SelectedItem?.ToString() ?? string.Empty;
            SettingsService.ReportPrinter = CmbReportPrinter.SelectedItem?.ToString() ?? string.Empty;
        }

        private void ChkVat_Changed(object sender, RoutedEventArgs e)
        {
            SettingsService.IsVatEnabled = ChkVat.IsChecked == true;
        }

        private void BtnTestDb_Click(object sender, RoutedEventArgs e)
        {
            DatabaseService.TestConnection(out string msg);
            MessageBox.Show(msg, "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
