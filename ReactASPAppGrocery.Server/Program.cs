using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using ReactASPAppGrocery.Server.Data;
using ReactASPAppGrocery.Server.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ReactASPAppGroceryServerContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ReactASPAppGroceryServerContext") ?? throw new InvalidOperationException("Connection string 'ReactASPAppGroceryServerContext' not found.")));

// Add services to the container.
builder.Services.AddScoped<IGroceryItemService, GroceryItemService>();
builder.Services.AddScoped<ISaleItemService, SaleItemService>();
builder.Services.AddScoped<IBannerGroceryItemsService, BannerGroceryItemsService>();

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllersWithViews();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{   
    // set swagger 2.0
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ReactASPAppGrocery.Server API", Version = "v1" });

    c.EnableAnnotations();
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use CORS middleware
app.UseCors("AllowReactApp");

app.UseAuthorization();

// Configure specific MVC routes
app.MapControllerRoute(
    name: "home",
    pattern: "Home/{action=Index}/{id?}",
    defaults: new { controller = "Home" });

// API routing
app.MapControllers();

// Fallback for React app (everything else goes to React)
app.MapFallbackToFile("/index.html");

app.Run();


// for xUnit tests 
public partial class Program { }