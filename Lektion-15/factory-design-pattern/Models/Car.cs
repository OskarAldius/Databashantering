using factory_design_pattern.Interfaces;

namespace factory_design_pattern.Models;

public class Car : Vehicle // Basklass -Base class
{
    public string? RegNumber { get; set; } = "ABC123";

    public override string GetVehicleName()
    {
        return $"{base.GetVehicleName()} {RegNumber}";
    }
}
