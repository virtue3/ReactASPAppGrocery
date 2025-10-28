namespace ReactASPAppGrocery.Server
{
    public class GroceryItemModel
    {
        public int Id { get; set; }
        // Name - Apple, Banana, ProteinBar, etc.
        public required string Name { get; set; }

        public required string Brand { get; set; }

        public int UPC { get; set; }

        // Quantity - 1, 2, 3, etc.
        public int Quantity { get; set; }

        // unit - kg, g, lb, oz, etc.
        public required string Unit { get; set; }

        // Category - Vegetable, Fruit, Meat, Dairy, etc.
        public required string Category  { get; set; }

        // uri for image
        public string? ImageUri { get; set; }

        // price
        public decimal Price { get; set; }
    }
}
