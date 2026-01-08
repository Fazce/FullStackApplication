using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();

// Standardize JSON output to use camelCase (industry standard for APIs) and be case-insensitive for input
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

var app = builder.Build();

/* CORS configuration
 * Affected by the use of Copilot. Below is a list of changes, contributions, and suggestions made by Copilot:
 * Suggested a permissive CORS policy for development and testing purposes
*/
// Enable permissive CORS for local development/tests. Restrict origins in production.
app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

// Shared product list used by both routes for backward compatibility
var products = new[]
{
    new Product
    {
        Id = 1,
        Name = "Laptop",
        Price = 1200.50,
        Stock = 25,
        Category = new Category { Id = 101, Name = "Electronics" }
    },
    new Product
    {
        Id = 2,
        Name = "Headphones",
        Price = 50.00,
        Stock = 100,
        Category = new Category { Id = 102, Name = "Accessories" }
    }
};

// Keep the old route working while adding the new one used by the frontend
app.MapGet("/api/products", () => products);
app.MapGet("/api/productlist", () => products);

app.Run();

/* Data models for products and categories
 * Affected by the use of Copilot. Below is a list of changes, contributions, and suggestions made by Copilot:
 * Suggested ways to define data models
*/
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Stock { get; set; }
    public Category? Category { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}