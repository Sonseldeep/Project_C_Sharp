using Simple_E_Commerce_Order_System.Domain;
using Simple_E_Commerce_Order_System.Dtos;

namespace Simple_E_Commerce_Order_System.Mappers;

public static class CustomerMapper
{
   public static CustomerDto ToDto(this Customer customer)
   {
      return new CustomerDto
      {
         Id = customer.Id,
         Name = customer.Name,
         Email = customer.Email
      };
   }
}