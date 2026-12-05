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
        private System.Collections.Generic.List<InventoryItem> _allItems = new();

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
            _allItems = DatabaseService.GetInventoryItems();
            CmbItem.ItemsSource = _allItems;
            if (CmbItem.Items.Count > 0) CmbItem.SelectedIndex = 0;
            GridSales.ItemsSource = DatabaseService.GetRecentInvoices();
            SyncDefaultPrice();
        }

        private void CmbItem_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Up || e.Key == System.Windows.Input.Key.Down || e.Key == System.Windows.Input.Key.Enter || e.Key == System.Windows.Input.Key.Tab)
                return;

            var q = CmbItem.Text.Trim().ToLowerInvariant();
            CmbItem.ItemsSource = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(i => i.Name.ToLowerInvariant().Contains(q) || i.Specs.ToLowerInvariant().Contains(q) || i.Barcode.Contains(q)).ToList();
            CmbItem.IsDropDownOpen = true;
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
            decimal paid = decimal.TryParse(TxtPaidAmount?.Text, out decimal p) ? p : grand;
            decimal remaining = Math.Max(0, grand - paid);

            TxtVatInfo.Text = remaining > 0
                ? $"الإجمالي: {grand:N3} | المتبقي (دين): {remaining:N3} {SettingsService.Currency}"
                : (SettingsService.IsVatEnabled ? "الإجمالي شامل 5% ضريبة:" : "الإجمالي (مدفوع بالكامل):");
            TxtCartTotal.Text = $"{grand:N3} {SettingsService.Currency}";
        }

        private void TxtDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) UpdateTotalDisplay();
        }

        private void CmbItem_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                SyncDefaultPrice();
                TxtCustomPrice.Focus();
                TxtCustomPrice.SelectAll();
                e.Handled = true;
            }
        }

        private void TxtCustomPrice_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                TxtQty.Focus();
                TxtQty.SelectAll();
                e.Handled = true;
            }
        }

        private void TxtQty_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnAddLine_Click(sender, e);
                CmbItem.Focus();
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
            if (!decimal.TryParse(TxtQty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("أدخل كمية صحيحة.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbItem.SelectedItem is InventoryItem item)
            {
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
            }
            else if (!string.IsNullOrWhiteSpace(CmbItem.Text) && decimal.TryParse(TxtCustomPrice?.Text, out decimal freePrice) && freePrice > 0)
            {
                _cart.Add(new InvoiceLine
                {
                    ItemId = 0,
                    ItemName = CmbItem.Text.Trim(),
                    Qty = qty,
                    BuyPrice = 0,
                    SellPrice = freePrice
                });
                CmbItem.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("اختر صنفاً من القائمة أو اكتب اسم الصنف وسعره لإضافته في عرض السعر.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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
                if (line.ItemId > 0)
                    totalFifoCost += DatabaseService.ConsumeFifoAndDeduct(line.ItemId, line.Qty, line.BuyPrice);
            }

            decimal paid = decimal.TryParse(TxtPaidAmount?.Text, out decimal p) ? p : grand;
            decimal remaining = Math.Max(0, grand - paid);
            var customerName = string.IsNullOrWhiteSpace(TxtCustomer.Text) ? "عميل نقدي" : TxtCustomer.Text.Trim();

            DatabaseService.AddInvoice(new InvoiceRecord
            {
                CustomerName = customerName,
                Date = DpInvoiceDate.SelectedDate ?? DateTime.Today,
                Type = remaining > 0 ? $"مدفوع {paid:N3} / دين {remaining:N3}" : payType,
                Total = grand,
                Profit = afterDiscount - totalFifoCost
            });

            if (remaining > 0)
            {
                DatabaseService.AddCustomerDebt(customerName, remaining);
            }

            _cart.Clear();
            if (TxtDiscount != null) TxtDiscount.Text = "0";
            if (TxtPaidAmount != null) TxtPaidAmount.Clear();
            UpdateTotalDisplay();
            LoadData();
            MessageBox.Show(
                remaining > 0
                    ? $"تم حفظ الفاتورة وترحيل المتبقي ({remaining:N3} {SettingsService.Currency}) إلى مديونية العميل ({customerName})!"
                    : "تم حفظ الفاتورة وخصم الكميات من المخزن بنجاح!",
                "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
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
                PageHeight = 1122,
                ColumnWidth = 793,
                PagePadding = new Thickness(36),
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI"),
                FlowDirection = FlowDirection.LeftToRight
            };

            // 1. Logo Banner
            try
            {
                var logoImg = new System.Windows.Controls.Image
                {
                    Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/Assets/logo.jpeg")),
                    Height = 85,
                    Stretch = System.Windows.Media.Stretch.Uniform
                };
                doc.Blocks.Add(new System.Windows.Documents.BlockUIContainer(logoImg) { Margin = new Thickness(0, 0, 0, 6) });
            }
            catch { }

            // 2. Company Details & Title
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"CR: {SettingsService.ShopCR}   |   TEL: {SettingsService.ShopPhone}\n{SettingsService.ShopAddress}"))
            { FontSize = 11, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) });
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(docTitle))
            { FontSize = 17, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 4, 0, 12) });

            // 3. Customer & Date Box
            var invDate = DpInvoiceDate.SelectedDate ?? DateTime.Today;
            var infoTable = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 14) };
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(130) });
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(230) });
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(120) });
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(240) });
            var infoRg = new System.Windows.Documents.TableRowGroup();
            var infoRow = new System.Windows.Documents.TableRow();
            var darkBg = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(89, 89, 89));
            infoRow.Cells.Add(MakeCell("Customer / العميل", true, darkBg, System.Windows.Media.Brushes.White));
            infoRow.Cells.Add(MakeCell(TxtCustomer.Text, false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            infoRow.Cells.Add(MakeCell("Date / التاريخ", true, darkBg, System.Windows.Media.Brushes.White));
            infoRow.Cells.Add(MakeCell(invDate.ToString("yyyy-MM-dd"), false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            infoRg.Rows.Add(infoRow);
            infoTable.RowGroups.Add(infoRg);
            doc.Blocks.Add(infoTable);

            // 4. Items Table (Black Header, Alternating Rows)
            var table = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 10) };
            table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(45) });
            table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(365) });
            table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(80) });
            table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(115) });
            table.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(115) });
            var rg = new System.Windows.Documents.TableRowGroup();

            var header = new System.Windows.Documents.TableRow();
            foreach (var h in new[] { "م", "Description / البيان", "Qty / الكمية", "Unit Price (OMR)", "Amount (OMR)" })
                header.Cells.Add(MakeCell(h, true, System.Windows.Media.Brushes.Black, System.Windows.Media.Brushes.White, TextAlignment.Center));
            rg.Rows.Add(header);

            int idx = 1;
            var altBg = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(243, 244, 246));
            foreach (var line in _cart)
            {
                var bg = (idx % 2 == 0) ? altBg : System.Windows.Media.Brushes.White;
                var row = new System.Windows.Documents.TableRow();
                row.Cells.Add(MakeCell(idx++.ToString(), false, bg, System.Windows.Media.Brushes.Black, TextAlignment.Center));
                row.Cells.Add(MakeCell(line.ItemName, false, bg, System.Windows.Media.Brushes.Black, TextAlignment.Left));
                row.Cells.Add(MakeCell(line.Qty.ToString("N0"), false, bg, System.Windows.Media.Brushes.Black, TextAlignment.Center));
                row.Cells.Add(MakeCell(line.SellPrice.ToString("N3"), false, bg, System.Windows.Media.Brushes.Black, TextAlignment.Right));
                row.Cells.Add(MakeCell(line.LineTotal.ToString("N3"), false, bg, System.Windows.Media.Brushes.Black, TextAlignment.Right));
                rg.Rows.Add(row);
            }
            table.RowGroups.Add(rg);
            doc.Blocks.Add(table);

            // 5. Totals Table (Hides VAT when disabled, hides Discount when 0)
            decimal sub = _cart.Sum(l => l.LineTotal);
            decimal discount = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal afterDiscount = Math.Max(0, sub - discount);
            decimal vat = afterDiscount * SettingsService.VatRate;
            decimal grand = afterDiscount + vat;

            var totTable = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 18) };
            totTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(490) });
            totTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(230) });
            var totRg = new System.Windows.Documents.TableRowGroup();

            var rSub = new System.Windows.Documents.TableRow();
            rSub.Cells.Add(MakeCell("Subtotal / المجموع الفرعي", true, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            rSub.Cells.Add(MakeCell($"{sub:N3} OMR", true, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black, TextAlignment.Right));
            totRg.Rows.Add(rSub);

            if (discount > 0)
            {
                var rDisc = new System.Windows.Documents.TableRow();
                rDisc.Cells.Add(MakeCell("Discount / الخصم", true, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
                rDisc.Cells.Add(MakeCell($"{discount:N3} OMR", true, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black, TextAlignment.Right));
                totRg.Rows.Add(rDisc);
            }

            if (SettingsService.IsVatEnabled)
            {
                var rVat = new System.Windows.Documents.TableRow();
                rVat.Cells.Add(MakeCell("VAT (5%) / ضريبة القيمة المضافة", true, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
                rVat.Cells.Add(MakeCell($"{vat:N3} OMR", true, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black, TextAlignment.Right));
                totRg.Rows.Add(rVat);
            }

            var rGrand = new System.Windows.Documents.TableRow();
            rGrand.Cells.Add(MakeCell("Grand Total / الإجمالي النهائي (OMR)", true, darkBg, System.Windows.Media.Brushes.White));
            rGrand.Cells.Add(MakeCell($"{grand:N3} OMR", true, darkBg, System.Windows.Media.Brushes.White, TextAlignment.Right));
            totRg.Rows.Add(rGrand);

            totTable.RowGroups.Add(totRg);
            doc.Blocks.Add(totTable);

            // 6. Footer Signatures
            var footTable = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 28, 0, 0) };
            for (int c = 0; c < 3; c++) footTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(240) });
            var footRg = new System.Windows.Documents.TableRowGroup();
            var footRow = new System.Windows.Documents.TableRow();
            foreach (var label in new[] { "Prepared By:\n\n______________________", "Customer Approval:\n\n______________________", "Company Stamp:\n\n______________________" })
                footRow.Cells.Add(new System.Windows.Documents.TableCell(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(label)) { FontSize = 11, TextAlignment = TextAlignment.Center }));
            footRg.Rows.Add(footRow);
            footTable.RowGroups.Add(footRg);
            doc.Blocks.Add(footTable);

            dlg.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator, $"{docTitle} - {TxtCustomer.Text}");
        }

        private static System.Windows.Documents.TableCell MakeCell(
            string text, bool bold, System.Windows.Media.Brush bg, System.Windows.Media.Brush fg, TextAlignment align = TextAlignment.Left)
        {
            return new System.Windows.Documents.TableCell(
                new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(text))
                {
                    FontSize = 11,
                    FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = fg,
                    TextAlignment = align,
                    Margin = new Thickness(0)
                })
            {
                Background = bg,
                BorderBrush = System.Windows.Media.Brushes.Black,
                BorderThickness = new Thickness(0.5),
                Padding = new Thickness(7, 5, 7, 5)
            };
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
