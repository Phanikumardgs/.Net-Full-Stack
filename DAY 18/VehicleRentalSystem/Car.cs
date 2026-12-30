namespace VehicleRentalSystem;

public class Car : Vehicle
{
    public int NumberOfSeats { get; set; }
    public string FuelType { get; set; }
    public bool IsACAvailable { get; set; }

    public Car(int id, string name, decimal price, string regNo, int seats, string fuelType, bool ac)
        : base(id, name, price)
    {
        RegistrationNumber = regNo;
        NumberOfSeats = seats;
        FuelType = fuelType;
        IsACAvailable = ac;
    }

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 500m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Number of Seats        : {NumberOfSeats}");
        Console.WriteLine($"Fuel Type              : {FuelType}");
        Console.WriteLine($"AC Available           : {(IsACAvailable ? "Yes" : "No")}");
    }
}
