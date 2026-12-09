using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
namespace Lab13
{
    public partial class LoginWindow : Window
    {
        string zz;
        public LoginWindow()
        {
            InitializeComponent();
            string d = AppDomain.CurrentDomain.BaseDirectory; string lp = Path.Combine(d, "Images", "logo.png");
            if (File.Exists(lp)) { BitmapImage bi = new BitmapImage(); bi.BeginInit(); bi.UriSource = new Uri(lp); bi.CacheOption = BitmapCacheOption.OnLoad; bi.EndInit(); imgLogo.Source = bi; }
        }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string u = txtLogin.Text; string p = pbPassword.Password;
            if (u != "")
            {
                string d = AppDomain.CurrentDomain.BaseDirectory; string f = Path.Combine(d, "users.txt");
                if (File.Exists(f))
                {
                    string[] a = File.ReadAllLines(f); int i = 0; bool ok = false; string nm = "";
                    while (i < a.Length)
                    {
                        string s = a[i];
                        if (s != null) { if (s != "") { if (s.StartsWith("#") == false) { string[] t = s.Split(';'); if (t.Length >= 3) { if (t[0] == u) { if (t[1] == p) { ok = true; nm = t[2]; } } } } } }
                        i = i + 1;
                    }
                    if (ok) { if (nm == "") { nm = u; } CatalogWindow w = new CatalogWindow(nm); w.Show(); Close(); }
                    else { MessageBox.Show("не тот логин", "ошибка!!!!!!", MessageBoxButton.OK, MessageBoxImage.Warning); }
                }
                else { MessageBox.Show("нет файла", "ошибка!!!!!!", MessageBoxButton.OK, MessageBoxImage.Warning); }
            }
            else { MessageBox.Show("ошибка!!!!!!", "ошибка!!!!!!", MessageBoxButton.OK, MessageBoxImage.Warning); txtLogin.Focus(); }
        }
        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow w = new CatalogWindow("гость"); w.Show(); Close();
        }
    }
}