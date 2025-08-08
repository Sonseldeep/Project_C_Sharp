namespace Simple_E_Commerce_Order_System.Domain;

public class Order
{
    public int Id { get; init; }
    public required Customer Customer { get; init; }
    public List<Product> Products { get; init; }
    public DateTime OrderDate { get; set; }
}