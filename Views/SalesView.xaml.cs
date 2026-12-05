using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class SalesView : UserControl
    {
        private readonly ObservableCollection<InvoiceLine> _cart = new();

        public SalesView()
        {
            InitializeComponent();
            GridCart.ItemsSource = _cart;
            LoadData();
            UpdateTotalDisplay();
        }

        private void LoadData()
        {
            CmbItem.ItemsSource = DatabaseService.GetInventoryItems();
            if (CmbItem.Items.Count > 0) CmbItem.SelectedIndex = 0;
            GridSales.ItemsSource = DatabaseService.GetRecentInvoices();
        }

        private void UpdateTotalDisplay()
        {
            decimal sub = _cart.Sum(l => l.LineTotal);
            decimal vat = sub * SettingsService.VatRate;
            decimal grand = sub + vat;
            TxtVatInfo.Text = SettingsService.IsVatEnabled ? "الإجمالي شامل 5% ضريبة:" : "الإجمالي (بدون ضريبة):";
            TxtCartTotal.Text = $"{grand:N3} {SettingsService.Currency}";
        }

        private void BtnAddLine_Click(object sender, RoutedEventArgs e)
        {
            if (CmbItem.SelectedItem is not InventoryItem item || !decimal.TryParse(TxtQty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("اختر صنفاً وأدخل كمية صحيحة.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _cart.Add(new InvoiceLine
            {
                ItemId = item.Id,
                ItemName = item.Name,
                Qty = qty,
                BuyPrice = item.BuyPrice,
                SellPrice = item.Price
            });
            UpdateTotalDisplay();
            TxtQty.Text = "1";
        }

        private void BtnSaveInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("الفاتورة فارغة! أضف صنفاً واحداً على الأقل.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal sub = _cart.Sum(l => l.LineTotal);
            decimal grand = sub + (sub * SettingsService.VatRate);
            var payType = (CmbPayType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "نقدي";

            DatabaseService.AddInvoice(new InvoiceRecord
            {
                CustomerName = string.IsNullOrWhiteSpace(TxtCustomer.Text) ? "عميل نقدي" : TxtCustomer.Text.Trim(),
                Date = DateTime.Today,
                Type = payType,
                Total = grand,
                Profit = _cart.Sum(l => l.LineProfit)
            });

            foreach (var line in _cart)
            {
                DatabaseService.DeductItemQty(line.ItemId, line.Qty);
            }

            _cart.Clear();
            UpdateTotalDisplay();
            LoadData();
            MessageBox.Show("تم حفظ الفاتورة وخصم الكميات من المخزن بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
