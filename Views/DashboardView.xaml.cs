using System;
using System.Linq;
using System.Windows.Controls;
using Friends.Services;

namespace Friends.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            var invoices = DatabaseService.GetRecentInvoices();
            var items = DatabaseService.GetInventoryItems();
            var capital = DatabaseService.GetCapitalEntries();
            var partners = DatabaseService.GetPartners();
            var assets = DatabaseService.GetFixedAssets();
            var repairs = DatabaseService.GetRepairs();

            var todayInvoices = invoices.Where(i => i.Date.Date == DateTime.Today).ToList();
            decimal salesToday = todayInvoices.Sum(i => i.Total);
            decimal profitToday = todayInvoices.Sum(i => i.Profit);
            decimal netCapital = partners.Sum(p => p.CapitalPaid)
                + capital.Sum(c => c.EntryType.Contains("مسحوبات") ? -c.Amount : c.Amount);
            decimal totalBookValue = assets.Sum(a => a.BookValue);
            int activeRepairs = repairs.Count(r => r.Status == "قيد الصيانة");

            TxtSalesToday.Text = $"{salesToday:N3} {SettingsService.Currency}";
            TxtProfitToday.Text = $"{profitToday:N3} {SettingsService.Currency}";
            TxtInvoicesCount.Text = invoices.Count.ToString();
            TxtItemsCount.Text = items.Count.ToString();
            TxtActiveRepairs.Text = activeRepairs.ToString();
            TxtNetBalance.Text = $"{(netCapital + totalBookValue):N3} {SettingsService.Currency}";

            GridRecentInvoices.ItemsSource = invoices.Take(8).ToList();
            GridLowStock.ItemsSource = items.Where(i => i.Qty <= 3).ToList();
        }
    }
}
