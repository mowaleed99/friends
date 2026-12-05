using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class QuotationView : UserControl
    {
        private readonly ObservableCollection<InvoiceLine> _lines = new();
        private List<InventoryItem> _allItems = new();

        public QuotationView()
        {
            InitializeComponent();
            DpDate.SelectedDate = DateTime.Today;
            GridLines.ItemsSource = _lines;
            _allItems = DatabaseService.GetInventoryItems();
            CmbItem.ItemsSource = _allItems;
            LoadHistory();
        }

        private void LoadHistory()
        {
            var list = DatabaseService.GetQuotations();
            GridHistory.ItemsSource = list;
            TxtQuoteNo.Text = $"Q-{(list.Count + 1):D3}";
        }

        private void SaveCurrentQuotation()
        {
            decimal sub = _lines.Sum(l => l.LineTotal);
            decimal disc = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal after = Math.Max(0, sub - disc);
            decimal grand = after + (after * SettingsService.VatRate);

            DatabaseService.AddQuotation(new QuotationRecord
            {
                QuoteNo = string.IsNullOrWhiteSpace(TxtQuoteNo.Text) ? "Q-001" : TxtQuoteNo.Text.Trim(),
                CustomerName = string.IsNullOrWhiteSpace(TxtCustomer.Text) ? "عميل" : TxtCustomer.Text.Trim(),
                Phone = TxtPhone.Text.Trim(),
                Date = DpDate.SelectedDate ?? DateTime.Today,
                Total = grand,
                ItemsSummary = string.Join(" | ", _lines.Select(l => $"{l.ItemName} x{l.Qty:N0}"))
            });
            LoadHistory();
        }

        private void BtnSaveQuote_Click(object sender, RoutedEventArgs e)
        {
            if (_lines.Count == 0)
            {
                MessageBox.Show("أضف أصنافاً أولاً لحفظ عرض السعر.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SaveCurrentQuotation();
            MessageBox.Show("تم حفظ عرض السعر في السجل بنجاح!", "Friends", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDeleteHistory_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is QuotationRecord q)
            {
                DatabaseService.DeleteById("Quotations", q.Id);
                LoadHistory();
            }
        }

        private void CmbItem_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Up || e.Key == System.Windows.Input.Key.Down || e.Key == System.Windows.Input.Key.Enter || e.Key == System.Windows.Input.Key.Tab)
                return;
            var q = CmbItem.Text.Trim().ToLowerInvariant();
            CmbItem.ItemsSource = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(i => i.Name.ToLowerInvariant().Contains(q) || i.Specs.ToLowerInvariant().Contains(q)).ToList();
            CmbItem.IsDropDownOpen = true;
        }

        private void CmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded && CmbItem.SelectedItem is InventoryItem item)
                TxtPrice.Text = item.Price.ToString("0.###");
        }

        private void TxtDiscount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) UpdateTotal();
        }

        private void UpdateTotal()
        {
            if (TxtTotal == null) return;
            decimal sub = _lines.Sum(l => l.LineTotal);
            decimal disc = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal after = Math.Max(0, sub - disc);
            decimal grand = after + (after * SettingsService.VatRate);
            TxtTotal.Text = $"{grand:N3} {SettingsService.Currency}";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string desc = CmbItem.SelectedItem is InventoryItem item
                ? (string.IsNullOrWhiteSpace(item.Specs) ? item.Name : $"{item.Name} ({item.Specs})")
                : CmbItem.Text.Trim();

            if (string.IsNullOrWhiteSpace(desc) || !decimal.TryParse(TxtPrice.Text, out decimal price) || price <= 0 || !decimal.TryParse(TxtQty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("أدخل وصف الصنف والسعر والكمية بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _lines.Add(new InvoiceLine { ItemId = 0, ItemName = desc, Qty = qty, SellPrice = price });
            CmbItem.Text = string.Empty;
            TxtPrice.Clear();
            TxtQty.Text = "1";
            UpdateTotal();
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is InvoiceLine line)
            {
                _lines.Remove(line);
                UpdateTotal();
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _lines.Clear();
            TxtDiscount.Text = "0";
            UpdateTotal();
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (_lines.Count == 0)
            {
                MessageBox.Show("أضف أصنافاً أولاً لطباعة عرض السعر.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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

            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"CR: {SettingsService.ShopCR}   |   TEL: {SettingsService.ShopPhone}\n{SettingsService.ShopAddress}"))
            { FontSize = 11, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) });
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run("QUOTATION  |  عرض سعر"))
            { FontSize = 17, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 4, 0, 12) });

            var darkBg = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(89, 89, 89));
            var infoTable = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 14) };
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(135) });
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(225) });
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(120) });
            infoTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(240) });
            var infoRg = new System.Windows.Documents.TableRowGroup();

            var r1 = new System.Windows.Documents.TableRow();
            r1.Cells.Add(MakeCell("Quotation No. / رقم العرض", true, darkBg, System.Windows.Media.Brushes.White));
            r1.Cells.Add(MakeCell(TxtQuoteNo.Text, false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            r1.Cells.Add(MakeCell("Date / التاريخ", true, darkBg, System.Windows.Media.Brushes.White));
            r1.Cells.Add(MakeCell((DpDate.SelectedDate ?? DateTime.Today).ToString("yyyy-MM-dd"), false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            infoRg.Rows.Add(r1);

            var r2 = new System.Windows.Documents.TableRow();
            r2.Cells.Add(MakeCell("Customer / العميل", true, darkBg, System.Windows.Media.Brushes.White));
            r2.Cells.Add(MakeCell(TxtCustomer.Text, false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            r2.Cells.Add(MakeCell("Phone / الهاتف", true, darkBg, System.Windows.Media.Brushes.White));
            r2.Cells.Add(MakeCell(TxtPhone.Text, false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
            infoRg.Rows.Add(r2);

            if (!string.IsNullOrWhiteSpace(TxtAddress.Text))
            {
                var r3 = new System.Windows.Documents.TableRow();
                r3.Cells.Add(MakeCell("Address / العنوان", true, darkBg, System.Windows.Media.Brushes.White));
                r3.Cells.Add(MakeCell(TxtAddress.Text, false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
                r3.Cells.Add(MakeCell("", false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
                r3.Cells.Add(MakeCell("", false, System.Windows.Media.Brushes.White, System.Windows.Media.Brushes.Black));
                infoRg.Rows.Add(r3);
            }
            infoTable.RowGroups.Add(infoRg);
            doc.Blocks.Add(infoTable);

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
            foreach (var line in _lines)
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

            decimal sub = _lines.Sum(l => l.LineTotal);
            decimal discount = decimal.TryParse(TxtDiscount?.Text, out decimal d) ? d : 0;
            decimal afterDiscount = Math.Max(0, sub - discount);
            decimal vat = afterDiscount * SettingsService.VatRate;
            decimal grand = afterDiscount + vat;

            var totTable = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 14) };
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

            if (!string.IsNullOrWhiteSpace(TxtNotes.Text))
            {
                doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"Terms & Notes / الشروط والملاحظات:\n{TxtNotes.Text}"))
                { FontSize = 11, BorderBrush = System.Windows.Media.Brushes.Black, BorderThickness = new Thickness(0.5), Padding = new Thickness(8), Margin = new Thickness(0, 0, 0, 18) });
            }

            var footTable = new System.Windows.Documents.Table { CellSpacing = 0, Margin = new Thickness(0, 18, 0, 0) };
            for (int c = 0; c < 3; c++) footTable.Columns.Add(new System.Windows.Documents.TableColumn { Width = new GridLength(240) });
            var footRg = new System.Windows.Documents.TableRowGroup();
            var footRow = new System.Windows.Documents.TableRow();
            foreach (var label in new[] { "Prepared By:\n\n______________________", "Customer Approval:\n\n______________________", "Company Stamp:\n\n______________________" })
                footRow.Cells.Add(new System.Windows.Documents.TableCell(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(label)) { FontSize = 11, TextAlignment = TextAlignment.Center }));
            footRg.Rows.Add(footRow);
            footTable.RowGroups.Add(footRg);
            doc.Blocks.Add(footTable);

            dlg.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator, $"Quotation {TxtQuoteNo.Text} - {TxtCustomer.Text}");
            SaveCurrentQuotation();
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
    }
}
