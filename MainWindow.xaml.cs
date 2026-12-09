using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Lab13
{
    public partial class CatalogWindow : Window
    {
        private readonly CatalogService _catalogService = new CatalogService();

        public CatalogWindow(string userName)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(userName)) tbUser.Text = userName;
            LoadLogo();
            btnFind_Click(null, null);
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

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearch.Text;
            string manufacturer = GetSelectedManufacturer();
            if (manufacturer == null) { ShowError(); return; }

            var found = _catalogService.Find(search, manufacturer);
            lvProducts.ItemsSource = found;
            tbStatus.Text = Constants.FoundPrefix + found.Count;

            if (found.Count == 0)
                MessageBox.Show(Constants.NothingFoundMessage, Constants.ErrorMessage, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void btnDiscountCount_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearch.Text;
            string manufacturer = GetSelectedManufacturer();
            if (manufacturer == null) { ShowError(); return; }

            int count = _catalogService.CountDiscounts(search, manufacturer);
            tbStatus.Text = Constants.DiscountCountPrefix + count;
        }

        private string GetSelectedManufacturer()
        {
            var item = cmbManufacturer.SelectedItem as ComboBoxItem;
            return item?.Content.ToString();
        }

        private void ShowError()
        {
            MessageBox.Show(Constants.ErrorMessage, Constants.ErrorMessage, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}