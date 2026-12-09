namespace Lab13
{
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public string Composition { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool HasDiscount { get; set; }
        public string ImageFileName { get; set; }
        public string ImagePath { get; set; }

        public decimal PriceWithDiscount
        {
            get
            {
                if (HasDiscount && Price > 0)
                    return Price - Price * Constants.DiscountRate;
                return Price;
            }
        }

        public string PriceText
        {
            get { return PriceWithDiscount.ToString("F2") + " руб."; }
        }

        public string QuantityText
        {
            get
            {
                if (Quantity > Constants.ManyStockThreshold)
                    return Constants.ManyQuantityText;
                return Constants.LowQuantityText;
            }
        }

        public bool IsLowStock
        {
            get { return Quantity > 0 && Quantity <= Constants.LowStockThreshold; }
        }
    }
}