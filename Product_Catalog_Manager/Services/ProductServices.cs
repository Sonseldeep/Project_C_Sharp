using Product_Catalog_Manager.Dtos;
using Product_Catalog_Manager.Models;

namespace Product_Catalog_Manager.Services;

public class ProductServices
{
    private readonly List<Product> _products;
    // constructor vitra data see garne

    public ProductServices()
    {
        _products =
        [
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1000.00m, Stock = 50 },
            new Product { Id = 2, Name = "Smartphone", Category = "Electronics", Price = 500.00m, Stock = 100 },
            new Product { Id = 3, Name = "Tablet", Category = "Electronics", Price = 300.00m, Stock = 75 },
            new Product { Id = 4, Name = "Headphones", Category = "Accessories", Price = 100.00m, Stock = 200 },
            new Product { Id = 5, Name = "Smartwatch", Category = "Accessories", Price = 250.00m, Stock = 150 },
            new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 200.00m, Stock = 80 },
            new Product { Id = 7, Name = "Keyboard", Category = "Accessories", Price = 50.00m, Stock = 300 },
            new Product { Id = 8, Name = "Mouse", Category = "Accessories", Price = 30.00m, Stock = 400 },
            new Product { Id = 9, Name = "Printer", Category = "Electronics", Price = 150.00m, Stock = 60 }

        ];
    }
    
    // Filter products by category

    public IEnumerable<Product> FilterByCategory(string category)
    {
        return _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }
    
    // Filter by price range

    public IEnumerable<Product> FilterByPriceRange(decimal minPrice, decimal maxPrice)
    {
        return _products.Where(p => p.Price >= minPrice && p.Price <= maxPrice);
    }
    
    // Search products by name : case insensitive
    public Product? SearchByName(string name)
    {
        return _products.FirstOrDefault(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        
    }
    
    // Sort products by price in ascending order

    public IEnumerable<Product> SortByPrice()
    {
        return _products.OrderBy(p => p.Price);
    }
    
    // sort products by name

    public IEnumerable<Product> SortByName()
    {
        return _products.OrderBy(p => p.Name);
    }
    
    // Pagination
    public IEnumerable<Product> GetPage(int pageNumber, int pageSize)
    {
        return _products.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }
    
    // Count total products

    public int GetTotalCount()
    {
        return _products.Count();
    }
    public int GetCountByCategory(string category)
    {
        return _products.Count(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<ProductDto> GetProductDtos()
    {
        return _products
            .Select(p => new ProductDto { Name = p.Name, Price = p.Price }
            );
    }
}