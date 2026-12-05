using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class SuppliersView : UserControl
    {
        public SuppliersView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var suppliers = DatabaseService.GetSuppliers();
            GridSuppliers.ItemsSource = suppliers;
            CmbSupplier.ItemsSource = suppliers;
            if (CmbSupplier.Items.Count > 0) CmbSupplier.SelectedIndex = 0;

            CmbItem.ItemsSource = DatabaseService.GetInventoryItems();
            if (CmbItem.Items.Count > 0) CmbItem.SelectedIndex = 0;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) || !decimal.TryParse(TxtBalance.Text, out decimal bal))
            {
                MessageBox.Show("من فضلك أدخل اسم المورد والرصيد بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddSupplier(new Supplier
            {
                Name = TxtName.Text.Trim(),
                Phone = TxtPhone.Text.Trim(),
                Balance = bal
            });

            TxtName.Clear();
            TxtPhone.Clear();
            TxtBalance.Text = "0";
            LoadData();
        }

        private void BtnPurchase_Click(object sender, RoutedEventArgs e)
        {
            if (CmbItem.SelectedItem is not InventoryItem item || !decimal.TryParse(TxtBuyQty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("اختر صنفاً وأدخل كمية صحيحة.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddItemQty(item.Id, qty);
            TxtBuyQty.Text = "1";
            MessageBox.Show($"تم تزويد المخزن بـ {qty} من ({item.Name}) بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
