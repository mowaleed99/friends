using System.Windows;
using Friends.Services;

namespace Friends
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            TxtPass.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (TxtPass.Password == SettingsService.AdminPassword)
            {
                SettingsService.IsAdminUnlocked = true;
                var main = new MainWindow();
                Application.Current.MainWindow = main;
                main.Show();
                Close();
            }
            else
            {
                MessageBox.Show("كلمة المرور غير صحيحة!", "Friends", MessageBoxButton.OK, MessageBoxImage.Error);
                TxtPass.Clear();
                TxtPass.Focus();
            }
        }
    }
}
