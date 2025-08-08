namespace Simple_E_Commerce_Order_System.Domain;

public class Product
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public decimal Price { get; set; }
}