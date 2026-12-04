using mvvm_design_pattern.Models;

namespace mvvm_design_pattern.ViewModels;

public class CustomerViewModel(Customer customer)
{
    public string CustomerName => $"{customer.FirstName} {customer.LastName}";
}
