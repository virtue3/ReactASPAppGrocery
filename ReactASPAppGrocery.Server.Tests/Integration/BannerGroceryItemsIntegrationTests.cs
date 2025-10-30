using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReactASPAppGrocery.Server.Data;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ReactASPAppGrocery.Server.Tests.Integration
{
    public class BannerGroceryItemsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public BannerGroceryItemsIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the existing DbContext registration
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ReactASPAppGroceryServerContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    // Add in-memory database for testing
                    services.AddDbContext<ReactASPAppGroceryServerContext>(options =>
                    {
                        options.UseInMemoryDatabase("InMemoryDbForTesting");
                    });
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetBannerGroceryItems_ReturnsSuccessStatusCode()
        {
            // Act
            var response = await _client.GetAsync("api/banner/items");

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task PostBannerGroceryItem_CreatesNewItem()
        {
            // Arrange
            var newItem = new
            {
                BannerTitle = "Integration Test Banner",
                BannerDescription = "Integration Test Description",
                BannerImageUri = "test-integration.jpg",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(7)
            };

            // Act
            var response = await _client.PostAsJsonAsync("api/banner/items", newItem);

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotNull(content);

            // Verify the item was created by getting all items
            var getResponse = await _client.GetAsync("api/banner/items");
            getResponse.EnsureSuccessStatusCode();
            var items = await getResponse.Content.ReadFromJsonAsync<BannerGroceryItemsModel[]>();
            Assert.NotNull(items);
            Assert.Contains(items, item => item.BannerTitle == newItem.BannerTitle);
        }

        [Fact]
        public async Task GetBannerGroceryItem_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("api/banner/items/999");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
