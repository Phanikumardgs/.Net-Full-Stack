namespace VehicleRentalSystem;

public class RentalService
{
    private readonly List<Vehicle> vehicles;
    private readonly List<Customer> customers;
    private readonly List<Rental> rentals;
    private int nextBookingId = 1000;

    public RentalService(List<Vehicle> vehicles, List<Customer> customers, List<Rental> rentals)
    {
        this.vehicles = vehicles;
        this.customers = customers;
        this.rentals = rentals;
    }

    // Static method overloads.
    public static decimal CalculateBill(decimal price) => price + Vehicle.CalculateGST(price);
    public static decimal CalculateBill(decimal price, int days) => CalculateBill(price * days);
    public static decimal CalculateBill(decimal price, int days, decimal discount)
    {
        decimal discounted = price * days * (1m - discount / 100m);
        return discounted + Vehicle.CalculateGST(discounted);
    }

    // Non-static overloads: search by ID, name, or maximum daily price.
    public Vehicle? SearchVehicle(int vehicleId) => vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);
    public Vehicle? SearchVehicle(string vehicleName) =>
        vehicles.FirstOrDefault(v => v.VehicleName.Contains(vehicleName, StringComparison.OrdinalIgnoreCase));
    public List<Vehicle> SearchVehicle(decimal maximumRentalPrice) =>
        vehicles.Where(v => v.RentalPricePerDay <= maximumRentalPrice).ToList();

    public void DisplayBooking(int bookingId, string customerName) =>
        Console.WriteLine($"Booking #{bookingId} belongs to {customerName}");
    public void DisplayBooking(string customerName, int bookingId) =>
        Console.WriteLine($"{customerName} - booking reference #{bookingId}");

    public static void RegisterCustomer(string customerName, string email, string phoneNumber, int age, string city)
    {
        Console.WriteLine($"Customer registration details: {customerName}, {email}, {phoneNumber}, {age}, {city}");
    }

    public static decimal CalculateTotalAdditionalCharges(params decimal[] charges) => charges.Sum();

    public Rental? BookVehicle(int vehicleId, string customerName, int rentalDays = 1,
        bool insuranceRequired = false, decimal discountPercentage = 0)
    {
        Vehicle? vehicle = SearchVehicle(vehicleId);
        Customer? customer = customers.FirstOrDefault(c =>
            c.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase));

        if (vehicle == null) { Console.WriteLine("Vehicle not found."); return null; }
        if (customer == null) { Console.WriteLine("Customer not found. Register the customer first."); return null; }
        if (!vehicle.IsAvailable) { Console.WriteLine("Selected vehicle is not available."); return null; }
        if (!Vehicle.ValidateRentalDays(rentalDays)) { Console.WriteLine("Rental days must be between 1 and 30."); return null; }
        if (discountPercentage < 0 || discountPercentage > 100) { Console.WriteLine("Discount must be between 0 and 100."); return null; }

        decimal baseAmount = vehicle.CalculateRental(rentalDays);
        decimal extra = insuranceRequired && vehicle is not Car ? 500m : 0m;
        decimal subtotal = baseAmount + extra;
        decimal discount = subtotal * discountPercentage / 100m;
        decimal taxable = subtotal - discount;
        decimal gst = Vehicle.CalculateGST(taxable);
        decimal final = taxable + gst;

        if (!vehicle.RentVehicle()) return null;

        var rental = new Rental(++nextBookingId, vehicle, customer, rentalDays,
            baseAmount, extra, discount, gst, final);
        rentals.Add(rental);
        Vehicle.totalBookings++;
        Vehicle.totalRevenue += final;
        DisplayInvoice(rental, insuranceRequired && vehicle is Car ? 500m : extra, discountPercentage);
        return rental;
    }

    private static void DisplayInvoice(Rental rental, decimal insurance, decimal discountPercentage)
    {
        Console.WriteLine("\n========== RENTAL INVOICE ==========");
        Console.WriteLine($"Booking ID             : {rental.BookingId}");
        Console.WriteLine($"Customer Name          : {rental.Customer.CustomerName}");
        Console.WriteLine($"Vehicle Name           : {rental.Vehicle.VehicleName}");
        Console.WriteLine($"Rental Days            : {rental.RentalDays}");
        Console.WriteLine($"Base Rental Amount     : Rs. {rental.BaseAmount:N2}");
        Console.WriteLine($"Additional/Insurance   : Rs. {insurance:N2}");
        Console.WriteLine($"Subtotal               : Rs. {rental.BaseAmount + insurance:N2}");
        Console.WriteLine($"Discount ({discountPercentage:N0}%)       : Rs. {rental.Discount:N2}");
        Console.WriteLine($"GST (18%)              : Rs. {rental.GST:N2}");
        Console.WriteLine($"Final Rental Amount    : Rs. {rental.FinalAmount:N2}");
        Console.WriteLine("Vehicle Booked Successfully!");
    }

    public void ReturnVehicle(int bookingId)
    {
        Rental? rental = rentals.FirstOrDefault(r => r.BookingId == bookingId && !r.IsReturned);
        if (rental == null) { Console.WriteLine("Active booking not found."); return; }
        rental.Vehicle.ReturnVehicle();
        rental.MarkReturned();
        Console.WriteLine("Vehicle returned successfully.");
    }

    public void DisplayAllVehicles()
    {
        if (vehicles.Count == 0) Console.WriteLine("No vehicles registered.");
        foreach (Vehicle vehicle in vehicles) vehicle.DisplayVehicleDetails();
    }

    public void DisplayAvailableVehicles()
    {
        var available = vehicles.Where(v => v.IsAvailable).ToList();
        if (available.Count == 0) Console.WriteLine("No vehicles currently available.");
        foreach (Vehicle vehicle in available) vehicle.DisplayVehicleDetails();
    }

    public void DisplayBookingHistory()
    {
        if (rentals.Count == 0) Console.WriteLine("No bookings yet.");
        foreach (Rental rental in rentals) rental.Display();
    }

    public void AddVehicle(Vehicle vehicle) => vehicles.Add(vehicle);
    public void AddCustomer(Customer customer) => customers.Add(customer);
    public List<Customer> Customers => customers;
    public List<Vehicle> Vehicles => vehicles;
}
