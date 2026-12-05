using System;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class ContractsView : UserControl
    {
        public ContractsView()
        {
            InitializeComponent();
            DpDueDate.SelectedDate = DateTime.Today.AddMonths(1);
            LoadData();
        }

        private void LoadData() => GridContracts.ItemsSource = DatabaseService.GetContracts();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCustomer.Text) ||
                string.IsNullOrWhiteSpace(TxtTitle.Text) ||
                !decimal.TryParse(TxtTotal.Text, out decimal total) ||
                !decimal.TryParse(TxtPaid.Text, out decimal paid))
            {
                MessageBox.Show("من فضلك أدخل بيانات العقد والمبالغ بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddContract(new ContractRecord
            {
                CustomerName = TxtCustomer.Text.Trim(),
                Title = TxtTitle.Text.Trim(),
                TotalAmount = total,
                PaidAmount = paid,
                NextDueDate = DpDueDate.SelectedDate ?? DateTime.Today.AddMonths(1)
            });

            TxtCustomer.Clear();
            TxtTitle.Clear();
            TxtTotal.Clear();
            TxtPaid.Text = "0";
            LoadData();
        }
    }
}
