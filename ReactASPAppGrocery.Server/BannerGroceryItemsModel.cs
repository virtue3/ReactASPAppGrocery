namespace ReactASPAppGrocery.Server
{
    public class BannerGroceryItemsModel
    {
        public int Id { get; set; }


        // if we stayed in pure MVC land I would just leverage the many to many relationship
        //public ICollection<GroceryItemModel> GroceryItems { get; set; } = new List<GroceryItemModel>();

        // given that we are leverage the api for the admin panel it's easier to deal with the foreign keys manually.
        public int[] GroceryItemIds { get; set; } = [];

        public required string BannerTitle { get; set; }

        public required  string BannerDescription { get; set; }

        public string? BannerImageUri { get; set; }

        public DateTime BannerStartDate { get; set; }

        public DateTime BannerEndDate { get; set; }

    }
}
