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
            var expenses = DatabaseService.GetExpenses();

            decimal salesToday = invoices.Where(i => i.Date.Date == DateTime.Today).Sum(i => i.Total);
            decimal totalRevenue = invoices.Sum(i => i.Total) + repairs.Sum(r => r.Cost);
            decimal grossProfit = invoices.Sum(i => i.Profit) + repairs.Sum(r => r.Cost);
            decimal totalExpenses = expenses.Sum(e => e.Amount) + assets.Sum(a => a.AccumulatedDepreciation);
            decimal netProfit = grossProfit - totalExpenses;

            decimal netCapital = partners.Sum(p => p.CapitalPaid)
                + capital.Sum(c => c.EntryType.Contains("مسحوبات") ? -c.Amount : c.Amount);
            decimal totalBookValue = assets.Sum(a => a.BookValue);
            int activeRepairs = repairs.Count(r => r.Status == "قيد الصيانة");

            TxtSalesToday.Text = $"{salesToday:N3} {SettingsService.Currency}";
            TxtTotalProfit.Text = $"{netProfit:N3} {SettingsService.Currency}";
            TxtInvoicesCount.Text = invoices.Count.ToString();
            TxtItemsCount.Text = items.Count.ToString();
            TxtActiveRepairs.Text = activeRepairs.ToString();
            TxtNetBalance.Text = $"{(netCapital + totalBookValue):N3} {SettingsService.Currency}";

            // Dynamic Bar Chart Heights (max bar height = 145px)
            decimal maxVal = Math.Max(1m, new[] { totalRevenue, grossProfit, totalExpenses, Math.Max(0, netProfit) }.Max());
            BarSales.Height = Math.Max(12, (double)(totalRevenue / maxVal) * 145);
            BarGross.Height = Math.Max(12, (double)(Math.Max(0, grossProfit) / maxVal) * 145);
            BarExp.Height = Math.Max(12, (double)(totalExpenses / maxVal) * 145);
            BarNet.Height = Math.Max(12, (double)(Math.Max(0, netProfit) / maxVal) * 145);

            LblBarSales.Text = totalRevenue.ToString("N3");
            LblBarGross.Text = grossProfit.ToString("N3");
            LblBarExp.Text = totalExpenses.ToString("N3");
            LblBarNet.Text = netProfit.ToString("N3");

            GridRecentInvoices.ItemsSource = invoices.Take(5).ToList();
        }
    }
}
