using System.Windows;

namespace Friends
{
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += (s, e) =>
            {
                MessageBox.Show($"حدث خطأ:\n{e.Exception.Message}\n\n{e.Exception.InnerException?.Message}", "Friends Error", MessageBoxButton.OK, MessageBoxImage.Error);
                e.Handled = true;
            };
        }
    }
}
