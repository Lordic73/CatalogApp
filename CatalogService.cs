using System;
using System.Collections.Generic;
using System.IO;

namespace Lab13
{
    public class CatalogService
    {
        private readonly List<Product> _products;

        public CatalogService()
        {
            _products = new List<Product>();
            LoadProducts();
        }

        private void LoadProducts()
        {
            _products.Add(new Product { Name = "Кроссовки Run", Category = "Спорт", Manufacturer = "Nike", Composition = "текстиль", Price = 8000, Quantity = 12, HasDiscount = false, ImageFileName = "p1.png" });
            _products.Add(new Product { Name = "Кроссовки Air", Category = "Спорт", Manufacturer = "Nike", Composition = "кожа", Price = 10000, Quantity = 3, HasDiscount = true, ImageFileName = "p2.png" });
            _products.Add(new Product { Name = "Туфли Office", Category = "Классика", Manufacturer = "Ralf", Composition = "кожа", Price = 5000, Quantity = 6, HasDiscount = false, ImageFileName = "p3.png" });
            _products.Add(new Product { Name = "Сапоги Winter", Category = "Сезон", Manufacturer = "Ralf", Composition = "нубук", Price = 7500, Quantity = 2, HasDiscount = true, ImageFileName = "p4.png" });
            _products.Add(new Product { Name = "Тапки Home", Category = "Дом", Manufacturer = "NoName", Composition = "текстиль", Price = 800, Quantity = 20, HasDiscount = false, ImageFileName = "p5.png" });
            _products.Add(new Product { Name = "Босоножки Summer", Category = "Сезон", Manufacturer = "Nike", Composition = "кожа", Price = 3200, Quantity = 5, HasDiscount = true, ImageFileName = "p6.png" });
        }

        /// <summary>
        /// Фильтрует список товаров по строке поиска и производителю.
        /// </summary>
        public List<Product> Find(string search, string manufacturer)
        {
            var result = new List<Product>();
            foreach (var product in _products)
            {
                if (Matches(product, search, manufacturer))
                {
                    SetImage(product);
                    result.Add(product);
                }
            }
            return result;
        }

        /// <summary>
        /// Подсчитывает количество товаров со скидкой, подходящих под фильтр.
        /// </summary>
        public int CountDiscounts(string search, string manufacturer)
        {
            int count = 0;
            foreach (var product in _products)
            {
                if (Matches(product, search, manufacturer) && product.HasDiscount && product.Price > 0)
                    count++;
            }
            return count;
        }

        private bool Matches(Product product, string search, string manufacturer)
        {
            bool nameMatches = string.IsNullOrEmpty(search) ||
                               (product.Name != null && product.Name.ToLower().Contains(search.ToLower()));
            bool manufacturerMatches = manufacturer == Constants.AllManufacturers ||
                                       product.Manufacturer == manufacturer;
            return nameMatches && manufacturerMatches;
        }

        private void SetImage(Product product)
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            string file = string.IsNullOrEmpty(product.ImageFileName) ? Constants.DefaultImageName : product.ImageFileName;
            string path = Path.Combine(dir, file);

            if (File.Exists(path))
                product.ImagePath = path;
            else
                product.ImagePath = Path.Combine(dir, Constants.DefaultImageName);
        }
    }
}