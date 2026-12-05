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
            var assets = DatabaseService.GetFixedAssets();

            decimal salesToday = invoices.Where(i => i.Date.Date == DateTime.Today).Sum(i => i.Total);
            decimal netCapital = capital.Sum(c => c.EntryType.Contains("مسحوبات") ? -c.Amount : c.Amount);
            decimal totalBookValue = assets.Sum(a => a.BookValue);

            TxtSalesToday.Text = salesToday.ToString("N2");
            TxtInvoicesCount.Text = invoices.Count.ToString();
            TxtItemsCount.Text = items.Count.ToString();
            TxtNetBalance.Text = (netCapital + totalBookValue).ToString("N2");
            GridLowStock.ItemsSource = items.Where(i => i.Qty <= 3).ToList();
        }
    }
}
