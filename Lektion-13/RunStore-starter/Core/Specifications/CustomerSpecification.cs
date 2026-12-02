using Core.Entities;

namespace Core.Specifications;

public class CustomerSpecification : BaseSpecification<Customer>
{


    public CustomerSpecification(string? searchValue, string? sort) : base(c => string.IsNullOrWhiteSpace(searchValue)
     || c.FirstName.ToLower().Contains(searchValue.ToLower())
     || c.LastName.ToLower().Contains(searchValue.ToLower())
     || c.Email.ToLower().Contains(searchValue.ToLower())
     )
    {
        switch (sort)
        {
            case "priceAsc":
                AddOrderByAscending(c => c.LastName);
                break;
            case "priceDesc":
                AddOrderByDescending(c => c.LastName);
                break;
            default:
                AddOrderByAscending(c => c.FirstName);
                break;
        }
        AddInclude("Addresses.PostalCode.City");
    }
}
