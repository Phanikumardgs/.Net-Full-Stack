namespace VehicleRentalSystem;

public class Bike : Vehicle
{
    public int EngineCapacity { get; set; }
    public bool HelmetAvailable { get; set; }
    public decimal Mileage { get; set; }

    public Bike(int id, string name, decimal price, string regNo, int engineCapacity, bool helmet, decimal mileage)
        : base(id, name, price)
    {
        RegistrationNumber = regNo;
        EngineCapacity = engineCapacity;
        HelmetAvailable = helmet;
        Mileage = mileage;
    }

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 100m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Engine Capacity        : {EngineCapacity} cc");
        Console.WriteLine($"Helmet Available       : {(HelmetAvailable ? "Yes" : "No")}");
        Console.WriteLine($"Mileage                : {Mileage} km/l");
    }
}
