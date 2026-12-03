using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class CustomerInfoViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;
    [ObservableProperty]
    public partial int Id { get; set; }
    [ObservableProperty]
    public partial string FirstName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string LastName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Address { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string AddressTypeName { get; set; } = string.Empty;



    public CustomerInfoViewModel()
    {
        PageTitle = "Kund information";
    }

    public CustomerInfoViewModel(IGenericRepository<Customer> repo)
    {
        PageTitle = "Kund information";
        _repo = repo;
    }

    public async Task LoadAsync(int customerId)
    {
        if (_repo is null) return;

        try
        {
            var customer = await _repo.FindByIdAsync(customerId);
            if (customer is null) return;

            var address = customer.Addresses.FirstOrDefault();

            Id = customer.Id;
            FirstName = customer.FirstName;
            LastName = customer.LastName;
            Email = customer.Email;
            Phone = customer.Phone ?? "Saknas";
            Address = address?.AddressLine ?? "Saknas";
            PostalCode = address?.PostalCode.Code ?? "Saknas";
            City = address?.PostalCode.City.Name ?? "Saknas";
            AddressTypeName = address?.AddressType.AddressTypeName ?? "Saknas";

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}