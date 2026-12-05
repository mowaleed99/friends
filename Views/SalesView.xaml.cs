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
            DpInvoiceDate.SelectedDate = DateTime.Today;
            GridCart.ItemsSource = _cart;
            LoadData();
            UpdateTotalDisplay();
        }

        private void LoadData()
        {
            CmbItem.ItemsSource = DatabaseService.GetInventoryItems();
            if (CmbItem.Items.Count > 0) CmbItem.SelectedIndex = 0;
            GridSales.ItemsSource = DatabaseService.GetRecentInvoices();
            SyncDefaultPrice();
        }

        private void CmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) SyncDefaultPrice();
        }

        private void SyncDefaultPrice()
        {
            if (TxtCustomPrice == null || CmbItem?.SelectedItem is not InventoryItem item) return;
            bool isWholesale = CmbPriceTier?.SelectedIndex == 1 && item.WholesalePrice > 0;
            decimal defaultPrice = isWholesale ? item.WholesalePrice : item.Price;
            TxtCustomPrice.Text = defaultPrice.ToString("0.###");
        }

        private void UpdateTotalDisplay()
        {
            if (TxtVatInfo == null || TxtCartTotal == null) return;
            decimal sub = _cart.Sum(l => l.LineTotal);
            decimal discount = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal afterDiscount = Math.Max(0, sub - discount);
            decimal vat = afterDiscount * SettingsService.VatRate;
            decimal grand = afterDiscount + vat;
            TxtVatInfo.Text = SettingsService.IsVatEnabled ? "الإجمالي شامل 5% ضريبة:" : "الإجمالي (بدون ضريبة):";
            TxtCartTotal.Text = $"{grand:N3} {SettingsService.Currency}";
        }

        private void TxtDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) UpdateTotalDisplay();
        }

        private void TxtQty_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnAddLine_Click(sender, e);
                e.Handled = true;
            }
        }

        private void UserControl_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control)
            {
                if (e.Key == System.Windows.Input.Key.S) { BtnSaveInvoice_Click(sender, e); e.Handled = true; }
                else if (e.Key == System.Windows.Input.Key.P) { BtnPrint_Click(sender, e); e.Handled = true; }
                else if (e.Key == System.Windows.Input.Key.Q) { BtnQuotation_Click(sender, e); e.Handled = true; }
            }
        }

        private void TxtScanBarcode_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Enter) return;
            var code = TxtScanBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code)) return;

            var items = DatabaseService.GetInventoryItems();
            var match = items.FirstOrDefault(i => i.Barcode == code || i.Id.ToString() == code);
            if (match != null)
            {
                bool isWholesale = CmbPriceTier.SelectedIndex == 1 && match.WholesalePrice > 0;
                _cart.Add(new InvoiceLine
                {
                    ItemId = match.Id,
                    ItemName = match.Name,
                    Qty = 1,
                    BuyPrice = match.BuyPrice,
                    SellPrice = isWholesale ? match.WholesalePrice : match.Price
                });
                UpdateTotalDisplay();
                TxtScanBarcode.Clear();
            }
            else
            {
                MessageBox.Show("لم يتم العثور على صنف بهذا الباركود.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAddLine_Click(object sender, RoutedEventArgs e)
        {
            if (CmbItem.SelectedItem is not InventoryItem item || !decimal.TryParse(TxtQty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("اختر صنفاً وأدخل كمية صحيحة.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isWholesale = CmbPriceTier.SelectedIndex == 1 && item.WholesalePrice > 0;
            decimal unitPrice = decimal.TryParse(TxtCustomPrice?.Text, out decimal custom) && custom > 0
                ? custom
                : (isWholesale ? item.WholesalePrice : item.Price);

            if (unitPrice <= item.BuyPrice)
            {
                MessageBox.Show(
                    $"تحذير! سعر البيع ({unitPrice:N3} {SettingsService.Currency}) أقل من أو يساوي سعر التكلفة ({item.BuyPrice:N3} {SettingsService.Currency}).\nلا يمكن البيع بسعر التكلفة أو بخسارة!",
                    "حماية التكلفة — Friends", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            _cart.Add(new InvoiceLine
            {
                ItemId = item.Id,
                ItemName = item.Name,
                Qty = qty,
                BuyPrice = item.BuyPrice,
                SellPrice = unitPrice
            });
            UpdateTotalDisplay();
            TxtQty.Text = "1";
            SyncDefaultPrice();
        }

        private void BtnRemoveCartLine_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is InvoiceLine line)
            {
                _cart.Remove(line);
                UpdateTotalDisplay();
            }
        }

        private void BtnSaveInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("الفاتورة فارغة! أضف صنفاً واحداً على الأقل.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal sub = _cart.Sum(l => l.LineTotal);
            decimal discount = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal afterDiscount = Math.Max(0, sub - discount);
            decimal grand = afterDiscount + (afterDiscount * SettingsService.VatRate);
            var payType = (CmbPayType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "نقدي";

            decimal totalFifoCost = 0;
            foreach (var line in _cart)
            {
                totalFifoCost += DatabaseService.ConsumeFifoAndDeduct(line.ItemId, line.Qty, line.BuyPrice);
            }

            DatabaseService.AddInvoice(new InvoiceRecord
            {
                CustomerName = string.IsNullOrWhiteSpace(TxtCustomer.Text) ? "عميل نقدي" : TxtCustomer.Text.Trim(),
                Date = DpInvoiceDate.SelectedDate ?? DateTime.Today,
                Type = payType,
                Total = grand,
                Profit = afterDiscount - totalFifoCost
            });

            _cart.Clear();
            if (TxtDiscount != null) TxtDiscount.Text = "0";
            UpdateTotalDisplay();
            LoadData();
            MessageBox.Show("تم حفظ الفاتورة وخصم الكميات من المخزن بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnReturnInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("أضف الأصناف المرتجعة أولاً.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            foreach (var line in _cart) DatabaseService.AddItemQty(line.ItemId, line.Qty);
            DatabaseService.AddInvoice(new InvoiceRecord
            {
                CustomerName = string.IsNullOrWhiteSpace(TxtCustomer.Text) ? "مرتجع مبيعات" : TxtCustomer.Text.Trim(),
                Date = DpInvoiceDate.SelectedDate ?? DateTime.Today,
                Type = "مرتجع",
                Total = -_cart.Sum(l => l.LineTotal),
                Profit = -_cart.Sum(l => l.LineProfit)
            });
            _cart.Clear();
            UpdateTotalDisplay();
            LoadData();
            MessageBox.Show("تم تسجيل مرتجع المبيعات وإرجاع الكميات للمخزن!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("أضف أصنافاً أولاً لطباعة الفاتورة.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            PrintA4Document("فاتورة مبيعات | SALES INVOICE");
        }

        private void BtnQuotation_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("أضف أصنافاً أولاً لعمل عرض أسعار.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            PrintA4Document("عرض سعر | QUOTATION");
        }

        private void PrintA4Document(string docTitle)
        {
            var dlg = new PrintDialog();
            if (dlg.ShowDialog() != true) return;

            var doc = new System.Windows.Documents.FlowDocument
            {
                PageWidth = 793,
                PagePadding = new Thickness(40),
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI"),
                FlowDirection = FlowDirection.RightToLeft
            };

            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(SettingsService.ShopName))
            { FontSize = 20, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center });
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"CR: {SettingsService.ShopCR}  |  TEL: {SettingsService.ShopPhone}\n{SettingsService.ShopAddress}"))
            { FontSize = 11, TextAlignment = TextAlignment.Center });
            var invDate = DpInvoiceDate.SelectedDate ?? DateTime.Today;
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"{docTitle}\nالعميل / Customer: {TxtCustomer.Text}   |   التاريخ / Date: {invDate:yyyy-MM-dd}"))
            { FontSize = 13, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 10, 0, 12) });

            var table = new System.Windows.Documents.Table { CellSpacing = 0 };
            for (int c = 0; c < 5; c++) table.Columns.Add(new System.Windows.Documents.TableColumn());
            var rg = new System.Windows.Documents.TableRowGroup();
            var header = new System.Windows.Documents.TableRow();
            foreach (var h in new[] { "م", "Description / البيان", "Qty / الكمية", "Unit Price (OMR)", "Amount (OMR)" })
                header.Cells.Add(new System.Windows.Documents.TableCell(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(h)) { FontWeight = FontWeights.Bold }) { BorderBrush = System.Windows.Media.Brushes.Gray, BorderThickness = new Thickness(0.5), Padding = new Thickness(6) });
            rg.Rows.Add(header);

            int idx = 1;
            foreach (var line in _cart)
            {
                var row = new System.Windows.Documents.TableRow();
                foreach (var val in new[] { idx++.ToString(), line.ItemName, line.Qty.ToString("N0"), line.SellPrice.ToString("N3"), line.LineTotal.ToString("N3") })
                    row.Cells.Add(new System.Windows.Documents.TableCell(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(val))) { BorderBrush = System.Windows.Media.Brushes.LightGray, BorderThickness = new Thickness(0.5), Padding = new Thickness(6) });
                rg.Rows.Add(row);
            }
            table.RowGroups.Add(rg);
            doc.Blocks.Add(table);

            decimal sub = _cart.Sum(l => l.LineTotal);
            decimal discount = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal afterDiscount = Math.Max(0, sub - discount);
            decimal vat = afterDiscount * SettingsService.VatRate;
            decimal grand = afterDiscount + vat;
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"\nSubtotal: {sub:N3} OMR\nDiscount: {discount:N3} OMR\nVAT (5%): {vat:N3} OMR\nGrand Total: {grand:N3} OMR"))
            { FontSize = 13, FontWeight = FontWeights.Bold });
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run("\nPrepared By: ____________     Customer Approval: ____________     Company Stamp: ____________"))
            { FontSize = 11, Margin = new Thickness(0, 20, 0, 0) });

            dlg.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator, $"{docTitle} - {TxtCustomer.Text}");
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog { FileName = $"Friends_Invoices_{DateTime.Today:yyyyMMdd}.csv", Filter = "Excel CSV (*.csv)|*.csv" };
            if (dlg.ShowDialog() != true) return;
            var sb = new System.Text.StringBuilder("sep=,\r\nId,Customer,Date,Type,Total,Profit\r\n");
            foreach (var inv in DatabaseService.GetRecentInvoices())
            {
                sb.AppendLine($"{inv.Id},{inv.CustomerName},{inv.Date:yyyy-MM-dd},{inv.Type},{inv.Total:F3},{inv.Profit:F3}");
            }
            System.IO.File.WriteAllText(dlg.FileName, sb.ToString(), new System.Text.UTF8Encoding(true));
            MessageBox.Show("تم تصدير سجل الفواتير إلى Excel بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
