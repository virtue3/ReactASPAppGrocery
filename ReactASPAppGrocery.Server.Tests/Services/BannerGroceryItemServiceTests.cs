using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server.Data;
using ReactASPAppGrocery.Server.Services;
using Xunit;

namespace ReactASPAppGrocery.Server.Tests.Services
{
    public class BannerGroceryItemServiceTests : IDisposable
    {
        private readonly ReactASPAppGroceryServerContext _context;
        private readonly BannerGroceryItemsService _service;

        public BannerGroceryItemServiceTests()
        {
            var options = new DbContextOptionsBuilder<ReactASPAppGroceryServerContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ReactASPAppGroceryServerContext(options);
            _service = new BannerGroceryItemsService(_context);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllItems()
        {
            // Arrange
            var item1 = new BannerGroceryItemsModel 
            { 
                BannerTitle = "Banner 1", 
                BannerDescription = "Description 1",
                BannerImageUri = "image1.jpg",
                BannerStartDate = DateTime.Now,
                BannerEndDate = DateTime.Now.AddDays(7)
            };
            var item2 = new BannerGroceryItemsModel 
            { 
                BannerTitle = "Banner 2", 
                BannerDescription = "Description 2",
                BannerImageUri = "image2.jpg",
                BannerStartDate = DateTime.Now,
                BannerEndDate = DateTime.Now.AddDays(14)
            };

            _context.BannerGroceryItemsModel.AddRange(item1, item2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsItem()
        {
            // Arrange
            var item = new BannerGroceryItemsModel 
            { 
                BannerTitle = "Test Banner", 
                BannerDescription = "Test Description",
                BannerImageUri = "test.jpg",
                BannerStartDate = DateTime.Now,
                BannerEndDate = DateTime.Now.AddDays(7)
            };

            _context.BannerGroceryItemsModel.Add(item);
            await _context.SaveChangesAsync();

            // Act
            var result = await _service.GetByIdAsync(item.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(item.BannerTitle, result.BannerTitle);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_AddsNewItem()
        {
            // Arrange
            var item = new BannerGroceryItemsModel 
            { 
                BannerTitle = "New Banner", 
                BannerDescription = "New Description",
                BannerImageUri = "new.jpg",
                BannerStartDate = DateTime.Now,
                BannerEndDate = DateTime.Now.AddDays(7)
            };

            // Act
            var result = await _service.CreateAsync(item);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            
            var itemInDb = await _context.BannerGroceryItemsModel.FindAsync(result.Id);
            Assert.NotNull(itemInDb);
            Assert.Equal(item.BannerTitle, itemInDb.BannerTitle);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
