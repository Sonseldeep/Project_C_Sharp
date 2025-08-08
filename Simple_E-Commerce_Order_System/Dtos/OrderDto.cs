using Simple_E_Commerce_Order_System.Domain;

namespace Simple_E_Commerce_Order_System.Dtos;

public class OrderDto
{
    public int Id { get; init; }
    public CustomerDto? Customer { get; init; }
    public List<ProductDto>? Products { get; init; }
    public DateTime OrderDate { get; set; }
}