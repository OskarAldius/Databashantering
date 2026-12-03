using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;
    private readonly IMapper? _mapper;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDto> Customers { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public CustomersViewModel()
    {
        PageTitle = "Kunder";
    }

    public CustomersViewModel(IGenericRepository<Customer> repo, IMapper mapper)
    {
        PageTitle = "Kunder";
        _mapper = mapper;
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
                var entities = await _repo.ListAsync(new CustomerSpecification(SearchValue, null));
                var customers = _mapper?.Map<List<CustomersListDto>>(entities);

                // var entities = await _repo.ListAsync(new CustomerSpecification(SearchValue, null));
                // Customers = new ObservableCollection<CustomersListDto>([.. entities.Select(p => p.MapTo())]);

                Customers = new ObservableCollection<CustomersListDto>(customers!);
            }

        }

        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
