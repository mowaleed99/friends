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

        private void BtnReturnPurchase_Click(object sender, RoutedEventArgs e)
        {
            if (CmbItem.SelectedItem is not InventoryItem item || !decimal.TryParse(TxtBuyQty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("اختر صنفاً وأدخل كمية صحيحة.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DatabaseService.DeductItemQty(item.Id, qty);
            TxtBuyQty.Text = "1";
            MessageBox.Show($"تم تسجيل مرتجع للمورد وخصم {qty} من ({item.Name}) من المخزن!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDownloadTemplate_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog { FileName = "Friends_Suppliers_Template.csv", Filter = "Excel CSV (*.csv)|*.csv" };
            if (dlg.ShowDialog() == true)
            {
                var csv = "sep=,\r\nName,Phone,Balance\r\nشركة التقنية الحديثة,92000000,0.000\r\n";
                System.IO.File.WriteAllText(dlg.FileName, csv, new System.Text.UTF8Encoding(true));
                MessageBox.Show("تم حفظ نموذج الموردين بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnImportExcel_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Excel CSV (*.csv)|*.csv" };
            if (dlg.ShowDialog() != true) return;
            var lines = System.IO.File.ReadAllLines(dlg.FileName, System.Text.Encoding.UTF8);
            int count = 0;
            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("sep=", System.StringComparison.OrdinalIgnoreCase) || line.StartsWith("Name", System.StringComparison.OrdinalIgnoreCase))
                    continue;
                var cols = line.Split(line.Contains(';') ? ';' : ',');
                if (cols.Length < 3) continue;
                if (decimal.TryParse(cols[2].Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal bal))
                {
                    DatabaseService.AddSupplier(new Supplier { Name = cols[0].Trim(), Phone = cols[1].Trim(), Balance = bal });
                    count++;
                }
            }
            LoadData();
            MessageBox.Show($"تم استيراد {count} مورد بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
