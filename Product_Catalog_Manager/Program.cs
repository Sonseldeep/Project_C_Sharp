using System;
using Product_Catalog_Manager.Services;

internal class Program
{
    public static void Main(string[] args)
    {
        var services = new ProductServices();
        Console.WriteLine("Welcome to the Product Catalog Manager!");

        Console.WriteLine("Products in Electronics category");
        foreach (var p in services.FilterByCategory("Electronics"))
        {
            Console.WriteLine($"{p.Name} -- {p.Price}");
        }

        Console.WriteLine();

        Console.WriteLine("Products prices between 10 and 200");
        foreach (var p in services.FilterByPriceRange(10,200))
        {
            Console.WriteLine($"{p.Name} -- {p.Price}");
        }

        Console.WriteLine();

        Console.WriteLine("Search product by name 'desk' ");
        var desk = services.SearchByName("desk");
        Console.WriteLine(desk is not null ? $"{desk.Name} found, Price: ${desk.Price}" : "Not found");
        Console.WriteLine();

        Console.WriteLine("Products sorted by Name in ascending order");
        foreach (var p in services.SortByName())
        {
            Console.WriteLine($"{p.Name} -- {p.Price}");
        }

        Console.WriteLine();

        Console.WriteLine("Pagination: page 2, 3 items per page");
        foreach (var p in services.GetPage(2,3))
        {
            Console.WriteLine($"{p.Name} -- {p.Price}");
        }

        Console.WriteLine();

        Console.WriteLine($"Total products: {services.GetCountByCategory("Furniture")}");
        Console.WriteLine();


        Console.WriteLine("Products Dto (name and price only)");
        foreach (var dto in services.GetProductDtos())
        {
            Console.WriteLine($"{dto.Name} -- {dto.Price}");
        }

        Console.WriteLine();
    }
}