using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly ICustomerRepository? _repo;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDto> Customers { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public CustomersViewModel()
    {
        PageTitle = "Kunder";
    }

    public CustomersViewModel(ICustomerRepository repo)
    {
        PageTitle = "Kunder";
        _repo = repo;
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadCustomers();
    }


    private async void Init()
    {
        await LoadCustomers();
    }
    private async Task LoadCustomers()
    {
        try
        {
            if (_repo is not null)
            {
                if (string.IsNullOrWhiteSpace(SearchValue))
                {
                    var entities = await _repo.ListAllAsync();
                    // Projicering
                    var customers = entities.Select(c => new CustomersListDto
                    {
                        Id = c.Id,
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Email = c.Email,
                        Phone = c.Phone ?? "Saknas",
                        Address = c.Addresses.First().AddressLine,
                        PostalCode = c.Addresses.First().PostalCode.Code,
                        City = c.Addresses.First().PostalCode.City.Name

                    });

                    Customers = new ObservableCollection<CustomersListDto>(customers);
                }
                else
                {
                    System.Console.WriteLine("Söker efter:" + SearchValue);
                    var entities = await _repo.FindByNameAsync(SearchValue);
                    var customers = entities.Select(c => new CustomersListDto
                    {
                        Id = c.Id,
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Email = c.Email,
                        Phone = c.Phone ?? "Saknas",
                        Address = c.Addresses.First().AddressLine,
                        PostalCode = c.Addresses.First().PostalCode.Code,
                        City = c.Addresses.First().PostalCode.City.Name
                    });
                    Customers = new ObservableCollection<CustomersListDto>(customers);
                }

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
