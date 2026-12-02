using System.Linq;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class CustomerMapping
{
    public static CustomersListDto MapTo(this Customer customer)
    {
        return new CustomersListDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            Phone = customer.Phone ?? "Saknas",
            Address = customer.Addresses.First().AddressLine,
            PostalCode = customer.Addresses.First().PostalCode.Code,
            City = customer.Addresses.First().PostalCode.City.Name
        };
    }
}
