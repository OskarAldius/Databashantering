using System.Runtime.CompilerServices;
using factory_design_pattern.Faactory;
using factory_design_pattern.Models;

namespace factory_design_pattern;

class Program
{
    static void Main()
    {
        Vehicle bike = VehicleFactory.CreateVehicle(VehicleTypeEnum.Bike);
        Vehicle car = VehicleFactory.CreateVehicle(VehicleTypeEnum.Car);

        bike.Manufacturer = "Crescent";
        bike.Model = "Super Sport XL";
        // bike.Wheels = 2;

        car.Manufacturer = "Volvo";
        car.Model = "XC60";
        // car.RegNumber = "ABC123";


        // System.Console.WriteLine(typeof(Bike));
        // System.Console.WriteLine(typeof(Car));

        System.Console.WriteLine(bike.GetVehicleName());
        System.Console.WriteLine(car.GetVehicleName());
    }
}
