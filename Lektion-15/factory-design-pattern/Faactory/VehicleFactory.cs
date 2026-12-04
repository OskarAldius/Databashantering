using factory_design_pattern.Models;

namespace factory_design_pattern.Faactory;

public class VehicleFactory
{
    public static Vehicle CreateVehicle(VehicleTypeEnum vehicleType)
    {
        return vehicleType switch
        {
            VehicleTypeEnum.Bike => new Bike(),
            VehicleTypeEnum.Car => new Car(),
            _ => new Bike()
        };
    }
}
