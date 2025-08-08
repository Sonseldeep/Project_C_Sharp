using Simple_E_Commerce_Order_System.Domain;
using Simple_E_Commerce_Order_System.Dtos;

namespace Simple_E_Commerce_Order_System.Mappers;

public static  class OrderMapper
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            Customer = order.Customer.ToDto(),
            Products = order.Products?.Select(p => p.ToDto()).ToList(),
            OrderDate = order.OrderDate
            
        };
    }
}