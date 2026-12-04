namespace factory_design_pattern.Interfaces;

public interface IVehicle
{
    string? Manufacturer { get; set; }
    string? Model { get; set; }
    string GetVehicleName();
}
