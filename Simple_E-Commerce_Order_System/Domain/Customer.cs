namespace Simple_E_Commerce_Order_System.Domain;

public class Customer
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
}