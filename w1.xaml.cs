using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Lab13
{
    public partial class LoginWindow : Window
    {
        private readonly LoginService _loginService = new LoginService();

        public LoginWindow()
        {
            InitializeComponent();
            LoadLogo();
        }

        private void LoadLogo()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "logo.png");
            if (File.Exists(path))
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.UriSource = new Uri(path);
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.EndInit();
                imgLogo.Source = bi;
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = pbPassword.Password;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show(Constants.ErrorMessage, Constants.ErrorMessage, MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLogin.Focus();
                return;
            }

            string userName = _loginService.Authenticate(login, password);

            if (userName == Constants.FileNotFoundMessage)
                MessageBox.Show(Constants.FileNotFoundMessage, Constants.ErrorMessage, MessageBoxButton.OK, MessageBoxImage.Warning);
            else if (userName != null)
                OpenCatalog(userName);
            else
                MessageBox.Show(Constants.InvalidLoginMessage, Constants.ErrorMessage, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            OpenCatalog("гость");
        }

        private void OpenCatalog(string userName)
        {
            var catalog = new CatalogWindow(userName);
            catalog.Show();
            Close();
        }
    }
}