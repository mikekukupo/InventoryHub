using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    const string cacheKey = "product_list";

    if (!cache.TryGetValue(cacheKey, out ProductDto[]? products))
    {
        // Copilot suggested caching the product list
        // to reduce repeated processing and improve response time.
        products =
        [
            new ProductDto(
                1,
                "Laptop",
                1200.50,
                25,
                new CategoryDto(101, "Electronics")
            ),
            new ProductDto(
                2,
                "Headphones",
                50.00,
                100,
                new CategoryDto(102, "Accessories")
            )
        ];

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        cache.Set(cacheKey, products, cacheOptions);
    }

    return Results.Ok(products);
});

app.Run();