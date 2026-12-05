using System;
using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class RepairsView : UserControl
    {
        public RepairsView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData() => GridRepairs.ItemsSource = DatabaseService.GetRepairs();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCustomer.Text) || string.IsNullOrWhiteSpace(TxtDevice.Text) || !decimal.TryParse(TxtCost.Text, out decimal cost))
            {
                MessageBox.Show("من فضلك أدخل اسم العميل والجهاز والتكلفة بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var status = (CmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "قيد الصيانة";
            DatabaseService.AddRepair(new RepairTicket
            {
                CustomerName = TxtCustomer.Text.Trim(),
                Phone = TxtPhone.Text.Trim(),
                Device = TxtDevice.Text.Trim(),
                Issue = TxtIssue.Text.Trim(),
                Status = status,
                Cost = cost,
                Date = DateTime.Today
            });

            TxtCustomer.Clear();
            TxtPhone.Clear();
            TxtDevice.Clear();
            TxtIssue.Clear();
            TxtCost.Text = "0";
            LoadData();
        }
    }
}
