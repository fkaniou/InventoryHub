//Copilot helped with CORS error fix in Console, the nested category in JSON response and output caching


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddOutputCache();

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());
app.UseOutputCache();

app.MapGet("/api/productlist", () => new[]
{
    new ProductDto(1, "Laptop", 1200.50m, 25,
        new CategoryDto(101, "Electronics")),
    new ProductDto(2, "Headphones", 50.00m, 100,
        new CategoryDto(102, "Accessories"))
})
.CacheOutput(policy => policy.Expire(TimeSpan.FromMinutes(1)));

app.Run();

public sealed record ProductDto(
    int Id,
    string Name,
    decimal Price,
    int Stock,
    CategoryDto Category);

public sealed record CategoryDto(int Id, string Name);