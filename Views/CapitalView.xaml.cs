using System;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class CapitalView : UserControl
    {
        public CapitalView()
        {
            InitializeComponent();
            DpAssetDate.SelectedDate = DateTime.Today;
            LoadData();
        }

        private void LoadData()
        {
            GridPartners.ItemsSource = DatabaseService.GetPartners();
            GridAssets.ItemsSource = DatabaseService.GetFixedAssets();
        }

        private void TxtPartnersCount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded || TxtPartnerShare == null) return;
            if (decimal.TryParse(TxtPartnersCount.Text, out decimal count) && count > 0)
            {
                TxtPartnerShare.Text = (100m / count).ToString("0.###");
            }
        }

        private void BtnAddPartner_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPartnerName.Text) ||
                !decimal.TryParse(TxtPartnerShare.Text, out decimal share) ||
                !decimal.TryParse(TxtPartnerCap.Text, out decimal cap))
            {
                MessageBox.Show("من فضلك أدخل اسم الشريك والنسبة ورأس المال بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddPartner(new Partner
            {
                Name = TxtPartnerName.Text.Trim(),
                SharePercent = share,
                CapitalPaid = cap
            });
            TxtPartnerName.Clear();
            TxtPartnerCap.Clear();
            LoadData();
        }

        private void BtnAddAsset_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtAssetName.Text) ||
                !decimal.TryParse(TxtAssetCost.Text, out decimal cost) ||
                !decimal.TryParse(TxtAssetRate.Text, out decimal rate))
            {
                MessageBox.Show("من فضلك أدخل اسم الأصل والتكلفة ونسبة الإهلاك بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddFixedAsset(new FixedAsset
            {
                Name = TxtAssetName.Text.Trim(),
                PurchaseDate = DpAssetDate.SelectedDate ?? DateTime.Today,
                Cost = cost,
                AnnualRate = rate
            });
            TxtAssetName.Clear();
            TxtAssetCost.Clear();
            LoadData();
        }
    }
}
