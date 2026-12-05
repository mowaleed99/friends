using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class CustomersView : UserControl
    {
        public CustomersView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData() => GridCustomers.ItemsSource = DatabaseService.GetCustomers();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) || !decimal.TryParse(TxtBalance.Text, out decimal bal))
            {
                MessageBox.Show("من فضلك أدخل اسم العميل والرصيد بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddCustomer(new Customer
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

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is Customer c)
            {
                DatabaseService.DeleteById("Customers", c.Id);
                LoadData();
            }
        }
    }
}
