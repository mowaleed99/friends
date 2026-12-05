using System;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class ExpensesView : UserControl
    {
        public ExpensesView()
        {
            InitializeComponent();
            DpDate.SelectedDate = DateTime.Today;
            LoadData();
        }

        private void LoadData() => GridExpenses.ItemsSource = DatabaseService.GetExpenses();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtDesc.Text) || !decimal.TryParse(TxtAmount.Text, out decimal amount))
            {
                MessageBox.Show("من فضلك أدخل البيان والمبلغ بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddExpense(new ExpenseEntry
            {
                Description = TxtDesc.Text.Trim(),
                Category = string.IsNullOrWhiteSpace(TxtCategory.Text) ? "تشغيل" : TxtCategory.Text.Trim(),
                Date = DpDate.SelectedDate ?? DateTime.Today,
                Amount = amount
            });

            TxtDesc.Clear();
            TxtAmount.Clear();
            LoadData();
        }
    }
}
