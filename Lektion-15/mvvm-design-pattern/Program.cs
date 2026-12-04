using mvvm_design_pattern.Models;
using mvvm_design_pattern.ViewModels;
using mvvm_design_pattern.Views;

namespace mvvm_design_pattern;

class Program
{
    static void Main()
    {
        Customer customer = new()
        {
            FirstName = "Nils",
            LastName = "Eriksson"
        };

        CustomerViewModel viewModel = new(customer);

        CustomerView view = new(viewModel);

        view.Display();
    }
}
