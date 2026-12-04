using factory_design_pattern.Interfaces;

namespace factory_design_pattern.Models;

public class Vehicle : IVehicle
{
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }

    public virtual string GetVehicleName()
    {
        return $"{Manufacturer} {Model}";
    }
}
