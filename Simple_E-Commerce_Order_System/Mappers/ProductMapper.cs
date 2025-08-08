using Simple_E_Commerce_Order_System.Domain;
using Simple_E_Commerce_Order_System.Dtos;

namespace Simple_E_Commerce_Order_System.Mappers;

public static class ProductMapper
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };
    }
}