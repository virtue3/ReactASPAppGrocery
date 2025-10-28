using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server;

namespace ReactASPAppGrocery.Server.Data
{
    public class ReactASPAppGroceryServerContext : DbContext
    {
        public ReactASPAppGroceryServerContext (DbContextOptions<ReactASPAppGroceryServerContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure SaleItem -> GroceryItem relationship
            modelBuilder.Entity<SaleItemModel>()
                .HasOne(s => s.GroceryItem)
                .WithMany()
                .HasForeignKey(s => s.GroceryItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleItemModel>()
                .Property(s => s.DiscountPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<GroceryItemModel>()
                .Property(s => s.Price)
                .HasPrecision(5, 2);


            base.OnModelCreating(modelBuilder);
        }

        public DbSet<ReactASPAppGrocery.Server.GroceryItemModel> GroceryItemModel { get; set; } = default!;
        public DbSet<ReactASPAppGrocery.Server.SaleItemModel> SaleItemModel { get; set; } = default!;
        public DbSet<ReactASPAppGrocery.Server.BannerGroceryItemsModel> BannerGroceryItemsModel { get; set; } = default!;
    }
}
