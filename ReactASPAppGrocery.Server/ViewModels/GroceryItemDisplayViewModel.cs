namespace ReactASPAppGrocery.Server.ViewModels
{
    public class GroceryItemDisplayViewModel
    {
        public GroceryItemModel GroceryItem { get; set; } = null!;
        public SaleItemModel? ActiveSale { get; set; }
        
        public bool IsOnSale => ActiveSale != null;
        public decimal DisplayPrice => GroceryItem.Price;
    }
}
