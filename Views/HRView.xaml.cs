using System.Windows;
using System.Windows.Controls;
using Friends.Models;
using Friends.Services;

namespace Friends.Views
{
    public partial class HRView : UserControl
    {
        public HRView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData() => GridHR.ItemsSource = DatabaseService.GetEmployees();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) ||
                !decimal.TryParse(TxtSalary.Text, out decimal sal) ||
                !decimal.TryParse(TxtBonus.Text, out decimal bonus) ||
                !decimal.TryParse(TxtDed.Text, out decimal ded))
            {
                MessageBox.Show("من فضلك أدخل بيانات الموظف والراتب بشكل صحيح.", "Friends", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DatabaseService.AddEmployee(new Employee
            {
                Name = TxtName.Text.Trim(),
                Role = TxtRole.Text.Trim(),
                BaseSalary = sal,
                Bonus = bonus,
                Deductions = ded
            });

            TxtName.Clear();
            TxtSalary.Clear();
            TxtBonus.Text = "0";
            TxtDed.Text = "0";
            LoadData();
        }
    }
}
