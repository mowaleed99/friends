using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class InventoryView : UserControl
    {
        private List<InventoryItem> _allItems = new();

        public InventoryView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _allItems = DatabaseService.GetInventoryItems();
            GridInventory.ItemsSource = _allItems;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded || GridInventory == null) return;
            var q = TxtSearch.Text.Trim().ToLowerInvariant();
            GridInventory.ItemsSource = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(i => i.Name.ToLowerInvariant().Contains(q)
                    || i.Category.ToLowerInvariant().Contains(q)
                    || i.Specs.ToLowerInvariant().Contains(q)
                    || i.Barcode.ToLowerInvariant().Contains(q)).ToList();
        }

        private void BtnGenBarcode_Click(object sender, RoutedEventArgs e)
        {
            TxtBarcode.Text = DateTime.Now.ToString("yyMMddHHmmss");
        }

        private void BtnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) ||
                !decimal.TryParse(TxtBuy.Text, out decimal buy) ||
                !decimal.TryParse(TxtSell.Text, out decimal sell) ||
                !decimal.TryParse(TxtWholesale.Text, out decimal wholesale) ||
                !decimal.TryParse(TxtQty.Text, out decimal qty))
            {
                MessageBox.Show("من فضلك أدخل بيانات الصنف والأسعار والكمية بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddInventoryItem(new InventoryItem
            {
                Name = TxtName.Text.Trim(),
                Barcode = TxtBarcode.Text.Trim(),
                Category = string.IsNullOrWhiteSpace(TxtCat.Text) ? "عام" : TxtCat.Text.Trim(),
                Specs = TxtSpecs.Text.Trim(),
                BuyPrice = buy,
                Price = sell,
                WholesalePrice = wholesale,
                Qty = qty
            });

            TxtName.Clear();
            TxtBarcode.Clear();
            TxtSpecs.Clear();
            TxtBuy.Clear();
            TxtSell.Clear();
            TxtWholesale.Text = "0";
            TxtQty.Text = "1";
            LoadData();
        }

        private void BtnDownloadTemplate_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                FileName = "Friends_Inventory_Template.csv",
                Filter = "Excel CSV (*.csv)|*.csv"
            };
            if (dlg.ShowDialog() == true)
            {
                var csv = "sep=,\r\n" +
                          "Name,Category,BuyPrice,SellPrice,Qty\r\n" +
                          "لابتوب Dell Latitude,لابتوب,180.000,230.000,5\r\n" +
                          "هارد SSD 512GB,قطع غيار,12.500,18.000,10\r\n";
                System.IO.File.WriteAllText(dlg.FileName, csv, new System.Text.UTF8Encoding(true));
                MessageBox.Show("تم حفظ نموذج الإكسيل بنجاح! افتحه بـ Excel واملأ الأصناف ثم اضغط (استيراد من Excel).", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnImportExcel_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Excel CSV (*.csv)|*.csv"
            };
            if (dlg.ShowDialog() != true) return;

            var lines = System.IO.File.ReadAllLines(dlg.FileName, System.Text.Encoding.UTF8);
            int count = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("sep=", System.StringComparison.OrdinalIgnoreCase) || line.StartsWith("Name", System.StringComparison.OrdinalIgnoreCase))
                    continue;

                var sep = line.Contains(';') ? ';' : ',';
                var cols = line.Split(sep);
                if (cols.Length < 5) continue;

                if (decimal.TryParse(cols[2].Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal buy) &&
                    decimal.TryParse(cols[3].Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal sell) &&
                    decimal.TryParse(cols[4].Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal qty))
                {
                    DatabaseService.AddInventoryItem(new InventoryItem
                    {
                        Name = cols[0].Trim(),
                        Category = cols[1].Trim(),
                        BuyPrice = buy,
                        Price = sell,
                        Qty = qty
                    });
                    count++;
                }
            }
            LoadData();
            MessageBox.Show($"تم استيراد {count} صنف بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSaveEdit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is InventoryItem item)
            {
                DatabaseService.UpdateInventoryItem(item);
                MessageBox.Show($"تم حفظ تعديلات ({item.Name}) بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is InventoryItem item)
            {
                DatabaseService.DeleteById("Items", item.Id);
                LoadData();
            }
        }

        private void BtnStocktake_Click(object sender, RoutedEventArgs e)
        {
            decimal totalQty = _allItems.Sum(i => i.Qty);
            decimal totalCost = _allItems.Sum(i => i.Qty * i.BuyPrice);
            decimal totalSell = _allItems.Sum(i => i.Qty * i.Price);
            MessageBox.Show(
                $"ملخص جرد المخزن:\n\n" +
                $"عدد الأصناف: {_allItems.Count}\n" +
                $"إجمالي القطع: {totalQty:N0}\n" +
                $"إجمالي التكلفة (شراء): {totalCost:N3} {SettingsService.Currency}\n" +
                $"إجمالي القيمة (بيع): {totalSell:N3} {SettingsService.Currency}",
                "جرد المخزن — Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
