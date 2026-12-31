//Suggested and producted by Copilot for keeping products in memory to avoid a lot of API calls

using System.Linq;
using System.Net.Http.Json;

namespace ClientApp.Services;

public sealed class ProductCatalogService(HttpClient http)
{
    private Product[]? products;
    private Task<Product[]?>? loadTask;

    public Task<Product[]?> GetProductsAsync()
    {
        if (products is not null)
        {
            return Task.FromResult<Product[]?>(products);
        }

        return loadTask ??= LoadProductsAsync();
    }

    private async Task<Product[]?> LoadProductsAsync()
    {
        try
        {
            var result = await http.GetFromJsonAsync<Product[]>("/api/productlist");

            if (result is not null &&
                result.All(product => product is not null && product.Category is not null))
            {
                products = result;
            }

            return result;
        }
        finally
        {
            loadTask = null;
        }
    }
}

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Category? Category { get; set; }
}

public sealed class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}