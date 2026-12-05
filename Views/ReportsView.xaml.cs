using System.Linq;
using System.Windows.Controls;
using Friends.Services;

namespace Friends.Views
{
    public partial class ReportsView : UserControl
    {
        public ReportsView()
        {
            InitializeComponent();
            var invoices = DatabaseService.GetRecentInvoices();
            var repairs = DatabaseService.GetRepairs();
            var expenses = DatabaseService.GetExpenses();
            var assets = DatabaseService.GetFixedAssets();
            var partners = DatabaseService.GetPartners();

            decimal totalRevenue = invoices.Sum(i => i.Total) + repairs.Sum(r => r.Cost);
            decimal grossProfit = invoices.Sum(i => i.Profit) + repairs.Sum(r => r.Cost);
            decimal totalExp = expenses.Sum(e => e.Amount);
            decimal totalDep = assets.Sum(a => a.AccumulatedDepreciation);
            decimal netProfit = grossProfit - totalExp - totalDep;

            TxtTotalSales.Text = $"{totalRevenue:N3} {SettingsService.Currency}";
            TxtTotalExpenses.Text = $"{totalExp:N3} {SettingsService.Currency}";
            TxtTotalDep.Text = $"{totalDep:N3} {SettingsService.Currency}";
            TxtNetProfit.Text = $"{netProfit:N3} {SettingsService.Currency}";

            GridPartnerShares.ItemsSource = partners.Select(p => new
            {
                p.Name,
                p.SharePercent,
                p.CapitalPaid,
                ProfitShare = netProfit * (p.SharePercent / 100m)
            }).ToList();
        }

        private void BtnPrintReport_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var dlg = new System.Windows.Controls.PrintDialog();
            if (dlg.ShowDialog() == true)
            {
                dlg.PrintVisual(this, "Friends Financial Report");
            }
        }
    }
}
