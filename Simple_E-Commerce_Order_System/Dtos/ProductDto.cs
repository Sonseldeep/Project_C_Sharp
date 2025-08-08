namespace Simple_E_Commerce_Order_System.Dtos;

public class ProductDto
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public decimal Price { get; set; }
}