using mvvm_design_pattern.ViewModels;

namespace mvvm_design_pattern.Views;

public class CustomerView(CustomerViewModel viewModel)
{
    public void Display()
    {
        System.Console.WriteLine(viewModel.CustomerName);
    }
}
