namespace ReactASPAppGrocery.Server
{
    public class SaleItemModel
    {
        public int Id { get; set; }
        
        // Reference to the grocery item on sale
        public int GroceryItemId { get; set; }
        public GroceryItemModel GroceryItem { get; set; } = null!;
        
        // Sale details
        public decimal DiscountPercentage { get; set; }
        
        // Sale period
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        // Sale description
        public string SaleDescription { get; set; } = string.Empty;
        
        // Is the sale currently active?
        public bool IsActive => DateTime.Now >= StartDate && DateTime.Now <= EndDate;
        
        // Computed price properties
        public decimal OriginalPrice => GroceryItem?.Price ?? 0;
        public decimal DiscountAmount => OriginalPrice * (DiscountPercentage / 100);
        public decimal SalePrice => OriginalPrice - DiscountAmount;
    }
}