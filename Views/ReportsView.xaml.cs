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
            TxtYear.Text = System.DateTime.Today.Year.ToString();
            LoadReport();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadReport();
        }

        private void BtnFilter_Click(object sender, System.Windows.RoutedEventArgs e) => LoadReport();

        private void LoadReport()
        {
            int month = CmbMonth.SelectedIndex;
            int.TryParse(TxtYear.Text, out int year);

            var invoices = DatabaseService.GetRecentInvoices().Where(i => (year == 0 || i.Date.Year == year) && (month <= 0 || i.Date.Month == month)).ToList();
            var repairs = DatabaseService.GetRepairs().Where(r => (year == 0 || r.Date.Year == year) && (month <= 0 || r.Date.Month == month)).ToList();
            var expenses = DatabaseService.GetExpenses().Where(x => (year == 0 || x.Date.Year == year) && (month <= 0 || x.Date.Month == month)).ToList();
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
