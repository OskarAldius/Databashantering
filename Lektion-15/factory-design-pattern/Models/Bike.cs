namespace factory_design_pattern.Models;

public class Bike : Vehicle
{
    public int Wheels { get; set; } = 2;


    public override string GetVehicleName()
    {
        return $"{base.GetVehicleName()} {Wheels}";
    }
}
