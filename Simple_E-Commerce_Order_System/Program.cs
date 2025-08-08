
using Simple_E_Commerce_Order_System.Domain;
using Simple_E_Commerce_Order_System.Dtos;
using Simple_E_Commerce_Order_System.Mappers;

internal class Program
{
    private static void Main(string[] args)
    {
        var customer = new Customer { Id = 1, Name = "Sandeep Shrestha", Email = "test@gmail.com" };
        List<Product> products = [
          new Product { Id=101, Name = "Laptop", Price = 1200.50m },
          new Product { Id=102, Name = "Smartphone", Price = 800},
          new Product { Id=103, Name = "Headphones", Price = 150.75m }
        ];
        var order = new Order
        {
            Id = 5001,
            Customer = customer,
            Products = products,
            OrderDate = DateTime.UtcNow,
        };

        var orderDto = order.ToDto();
        Console.WriteLine("Order DTO:");
        Console.WriteLine($"Order Id: {orderDto.Id}");
        Console.WriteLine($"Customer: {orderDto.Customer?.Name} ({orderDto.Customer?.Email})");
        Console.WriteLine("Products:");
        
        foreach (var p in orderDto.Products ?? new List<ProductDto>())
        {
            Console.WriteLine($" - {p.Name} (${p.Price})");
        }
        Console.WriteLine($"Order Date: {orderDto.OrderDate}");
    }
}