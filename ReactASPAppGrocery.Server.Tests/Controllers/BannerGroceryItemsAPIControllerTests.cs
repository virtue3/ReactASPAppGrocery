using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using ReactASPAppGrocery.Server.Controllers;
using ReactASPAppGrocery.Server.Data;
using ReactASPAppGrocery.Server.Services;
using Xunit;

namespace ReactASPAppGrocery.Server.Tests.Controllers
{
    public class BannerGroceryItemsAPIControllerTests
    {
        private readonly Mock<IBannerGroceryItemsService> _mockService;
        private readonly BannerGroceryItemsModelsAPIController _controller;

        public BannerGroceryItemsAPIControllerTests()
        {
            _mockService = new Mock<IBannerGroceryItemsService>();
            _controller = new BannerGroceryItemsModelsAPIController(_mockService.Object);
        }

        [Fact]
        public async Task GetBannerGroceryItems_ReturnsOkResult_WithListOfItems()
        {
            // Arrange
            var expectedItems = new List<BannerGroceryItemsModel>
            {
                new BannerGroceryItemsModel 
                { 
                    Id = 1, 
                    BannerTitle = "Test Banner", 
                    BannerDescription = "Test Description" 
                }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(expectedItems);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var items = Assert.IsAssignableFrom<IEnumerable<BannerGroceryItemsModel>>(okResult.Value);
            Assert.Single(items);
        }

        [Fact]
        public async Task GetBannerGroceryItem_WithValidId_ReturnsOkResult()
        {
            // Arrange
            var expectedItem = new BannerGroceryItemsModel 
            { 
                Id = 1, 
                BannerTitle = "Test Banner", 
                BannerDescription = "Test Description" 
            };
            _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(expectedItem);

            // Act
            var result = await _controller.GetItem(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var item = Assert.IsType<BannerGroceryItemsModel>(okResult.Value);
            Assert.Equal(expectedItem.Id, item.Id);
        }

        [Fact]
        public async Task GetBannerGroceryItem_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((BannerGroceryItemsModel?)null);

            // Act
            var result = await _controller.GetItem(999);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
