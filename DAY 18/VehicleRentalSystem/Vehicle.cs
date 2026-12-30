using System;

namespace VehicleRentalSystem;

public class Vehicle
{
    private int vehicleId;
    private string vehicleName;
    private string registrationNumber;
    private decimal rentalPricePerDay;
    private bool isAvailable;

    public static string companyName;
    public static int totalVehicles;
    public static int totalBookings;
    public static decimal totalRevenue;

    public const decimal GST_RATE = 18m;
    public const int MAX_RENTAL_DAYS = 30;
    public readonly DateTime registrationDate;

    static Vehicle()
    {
        companyName = "DriveEasy Vehicle Rentals";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0m;
        Console.WriteLine("[Static constructor] Vehicle class initialized.");
    }

    public Vehicle() : this(0, "Unregistered Vehicle", 500m)
    {
        Console.WriteLine("[Constructor] Parameterless Vehicle constructor completed.");
    }

    public Vehicle(int vehicleId, string vehicleName) : this(vehicleId, vehicleName, 500m)
    {
        Console.WriteLine("[Constructor] Vehicle(id, name) completed.");
    }

    public Vehicle(int vehicleId, string vehicleName, decimal rentalPricePerDay)
    {
        this.vehicleId = vehicleId == 0 ? GetNextVehicleId() : vehicleId;
        this.vehicleName = vehicleName;
        this.rentalPricePerDay = rentalPricePerDay > 0 ? rentalPricePerDay : 500m;
        this.registrationNumber = "TEMP-" + this.vehicleId;
        this.isAvailable = true;
        this.registrationDate = DateTime.Now;
        totalVehicles++;
        Console.WriteLine($"[Constructor] Vehicle {this.vehicleId} initialized. Total vehicles: {totalVehicles}");
    }

    public Vehicle(Vehicle existing) : this(GetNextVehicleId(), existing.vehicleName + " (Copy)", existing.rentalPricePerDay)
    {
        this.registrationNumber = "COPY-" + this.vehicleId;
        this.isAvailable = true;
        Console.WriteLine("[Constructor] Copy constructor completed with a new ID.");
    }

    private static int GetNextVehicleId() => 100 + totalVehicles + 1;

    public int VehicleId => vehicleId;
    public string VehicleName { get => vehicleName; set => vehicleName = value; }
    public string VehicleColor { get; set; } = "White";
    public string RegistrationNumber { get => registrationNumber; init => registrationNumber = value; }
    public decimal RentalPricePerDay
    {
        get => rentalPricePerDay;
        set
        {
            if (value <= 0)
                Console.WriteLine("Invalid rental price. Price must be greater than zero.");
            else
                rentalPricePerDay = value;
        }
    }
    public bool IsAvailable { get => isAvailable; protected set => isAvailable = value; }
    public int RentalDays { get; set; } = 1;
    public decimal TotalRentalAmount => RentalPricePerDay * RentalDays;
    public decimal GSTAmount => TotalRentalAmount * GST_RATE / 100m;

    public virtual decimal CalculateRental(int days) => RentalPricePerDay * days;

    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine("\n========== VEHICLE DETAILS ==========");
        Console.WriteLine($"Vehicle ID             : {VehicleId}");
        Console.WriteLine($"Vehicle Name           : {VehicleName}");
        Console.WriteLine($"Vehicle Type           : {GetType().Name}");
        Console.WriteLine($"Registration Number    : {RegistrationNumber}");
        Console.WriteLine($"Rental Price/Day       : Rs. {RentalPricePerDay:N2}");
        Console.WriteLine($"Vehicle Color          : {VehicleColor}");
        Console.WriteLine($"Registration Date      : {registrationDate:g}");
        Console.WriteLine($"Availability           : {(IsAvailable ? "Available" : "Rented")}");
    }

    public bool RentVehicle()
    {
        if (!IsAvailable) return false;
        IsAvailable = false;
        return true;
    }

    public void ReturnVehicle() => IsAvailable = true;
    public decimal CalculateRentalAmount(int days) => CalculateRental(days);

    public void UpdateRentalPrice(decimal price) => RentalPricePerDay = price;

    public static void DisplayCompanyDetails()
    {
        Console.WriteLine($"\nCompany: {companyName}");
        Console.WriteLine($"GST rate: {GST_RATE}% | Maximum rental days: {MAX_RENTAL_DAYS}");
    }

    public static void DisplayStatistics()
    {
        Console.WriteLine($"\nTotal vehicles: {totalVehicles}");
        Console.WriteLine($"Total bookings: {totalBookings}");
        Console.WriteLine($"Total revenue: Rs. {totalRevenue:N2}");
    }

    public static decimal CalculateGST(decimal amount) => amount * GST_RATE / 100m;
    public static bool ValidateRentalDays(int days) => days >= 1 && days <= MAX_RENTAL_DAYS;

    public static void CalculateRentalBill(decimal rentalPricePerDay, int rentalDays,
        out decimal baseRentalAmount, out decimal gstAmount, out decimal finalRentalAmount)
    {
        baseRentalAmount = rentalPricePerDay * rentalDays;
        gstAmount = CalculateGST(baseRentalAmount);
        finalRentalAmount = baseRentalAmount + gstAmount;
    }

    public static void DisplayRentalPrice(in decimal rentalPrice)
    {
        Console.WriteLine($"Rental price (in parameter): Rs. {rentalPrice:N2}");
        // An 'in' parameter is read-only and cannot be reassigned here.
    }
}
