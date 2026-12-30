using System.Globalization;

namespace VehicleRentalSystem;

internal class Program
{
    private static readonly List<Vehicle> vehicles = new();
    private static readonly List<Customer> customers = new();
    private static readonly List<Rental> rentals = new();
    private static RentalService service = null!;

    private static void Main()
    {
        service = new RentalService(vehicles, customers, rentals);
        SeedData();
        DemonstrateConcepts();

        while (true)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       VEHICLE RENTAL MANAGEMENT");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Display Available Vehicles");
            Console.WriteLine("4. Register Customer");
            Console.WriteLine("5. Search Vehicle");
            Console.WriteLine("6. Book Vehicle");
            Console.WriteLine("7. Return Vehicle");
            Console.WriteLine("8. Calculate Rental Bill");
            Console.WriteLine("9. Display Booking History");
            Console.WriteLine("10. Display Company Statistics");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1: AddVehicle(); break;
                case 2: service.DisplayAllVehicles(); break;
                case 3: service.DisplayAvailableVehicles(); break;
                case 4: RegisterCustomer(); break;
                case 5: SearchVehicle(); break;
                case 6: BookVehicle(); break;
                case 7: ReturnVehicle(); break;
                case 8: CalculateBillDemo(); break;
                case 9: service.DisplayBookingHistory(); break;
                case 10: Vehicle.DisplayCompanyDetails(); Vehicle.DisplayStatistics(); break;
                case 0: Console.WriteLine("Thank you for using DriveEasy Rentals."); return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private static void SeedData()
    {
        vehicles.Add(new Car(101, "Hyundai Creta", 1500m, "AP39AB1234", 5, "Petrol", true) { VehicleColor = "White" });
        vehicles.Add(new Car(102, "Maruti Swift", 1200m, "TS09CD5678", 5, "Petrol", true) { VehicleColor = "Red" });
        vehicles.Add(new Bike(201, "Royal Enfield Classic", 500m, "AP39BI1111", 350, true, 35m));
        vehicles.Add(new Bike(202, "Yamaha FZ", 400m, "TS09BI2222", 150, true, 45m));
        vehicles.Add(new Truck(301, "Tata Ace", 3000m, "AP39TR3333", 1.5m, 4, 1.5m));
        vehicles.Add(new Truck(302, "Ashok Leyland", 4500m, "TS09TR4444", 7m, 6, 7m));

        customers.Add(new Customer("Ravi Kumar", "ravi@example.com", "9876543210", 25, "Hyderabad"));
        customers.Add(new Customer("Priya Sharma", "priya@example.com", "9876501234", 23, "Ghatkesar"));
    }

    private static void DemonstrateConcepts()
    {
        Console.WriteLine("\n--- CONCEPT DEMONSTRATIONS ---");
        Vehicle.DisplayCompanyDetails();

        // Instance fields are per object; static fields are shared.
        Vehicle first = vehicles[0];
        Vehicle second = vehicles[1];
        Console.WriteLine($"Separate instance values: {first.VehicleName} / {second.VehicleName}");
        Console.WriteLine($"Shared static vehicle count: {Vehicle.totalVehicles}");

        // Copy constructor creates a separate object with a new ID.
        Vehicle copied = new Vehicle(first);
        Console.WriteLine($"Copied vehicle: {copied.VehicleName}, new ID: {copied.VehicleId}");

        // Private constructor is exposed only through the factory method.
        RentalConfiguration configuration = RentalConfiguration.Create();
        Console.WriteLine($"Rental configuration loaded. Helmet charge: Rs. {configuration.HelmetCharge}");

        // Write-only PIN property; the PIN is never displayed.
        customers[0].SetSamplePin("1234");
        customers[1].SetSamplePin("12x4");

        // Named arguments, called in different parameter orders.
        RentalService.RegisterCustomer(customerName: "Demo Customer", email: "demo@example.com",
            phoneNumber: "9000000000", age: 22, city: "Hyderabad");
        RentalService.RegisterCustomer(city: "Warangal", age: 24, phoneNumber: "9111111111",
            email: "named@example.com", customerName: "Named Arguments Demo");

        // params method: zero, two, three and five arguments.
        Console.WriteLine($"Additional charges (0): {RentalService.CalculateTotalAdditionalCharges()}");
        Console.WriteLine($"Additional charges (2): {RentalService.CalculateTotalAdditionalCharges(100m, 500m)}");
        Console.WriteLine($"Additional charges (3): {RentalService.CalculateTotalAdditionalCharges(100m, 500m, 200m)}");
        Console.WriteLine($"Additional charges (5): {RentalService.CalculateTotalAdditionalCharges(100m, 500m, 200m, 50m, 75m)}");

        // Optional parameters: required-only and all/named optional arguments.
        Console.WriteLine("Optional-parameter booking examples are demonstrated using the menu's booking workflow.");
        _ = service.BookVehicle(vehicleId: -1, customerName: "Missing Customer");
        _ = service.BookVehicle(vehicleId: -1, customerName: "Missing Customer",
            rentalDays: 3, insuranceRequired: true, discountPercentage: 10m);

        // in parameter and out parameters.
        decimal price = 1000m;
        Vehicle.DisplayRentalPrice(in price);
        Vehicle.CalculateRentalBill(price, 5, out decimal baseAmount, out decimal gst, out decimal finalAmount);
        Console.WriteLine($"out parameters => Base: Rs. {baseAmount:N2}, GST: Rs. {gst:N2}, Final: Rs. {finalAmount:N2}");

        // Overloaded static and instance methods.
        Console.WriteLine($"CalculateBill(price): {RentalService.CalculateBill(1000m):N2}");
        Console.WriteLine($"CalculateBill(price, days): {RentalService.CalculateBill(1000m, 5):N2}");
        Console.WriteLine($"CalculateBill(price, days, discount): {RentalService.CalculateBill(1000m, 5, 10m):N2}");
        Console.WriteLine($"Search by ID: {service.SearchVehicle(101)?.VehicleName}");
        Console.WriteLine($"Search by name: {service.SearchVehicle("Yamaha")?.VehicleName}");
        Console.WriteLine($"Search by max price: {service.SearchVehicle(600m).Count} vehicle(s)");
        service.DisplayBooking(1001, "Ravi Kumar");
        service.DisplayBooking("Priya Sharma", 1002);

        DemonstrateCastingAndPolymorphism();
    }

    private static void DemonstrateCastingAndPolymorphism()
    {
        byte b = 12; int i = b;
        int number = 123; long longNumber = number; double doubleNumber = number;
        char letter = 'A'; int charCode = letter;
        Console.WriteLine($"Implicit casts: byte {b}->int {i}; int {number}->long {longNumber}; int->double {doubleNumber}; char {letter}->int {charCode}");

        double d = 123.75; int fromDouble = (int)d;
        decimal money = 999.99m; int fromDecimal = (int)money;
        long large = 123456; int fromLong = (int)large;
        int code = 66; char fromInt = (char)code;
        Console.WriteLine($"Explicit casts: {d}->{fromDouble}; {money}->{fromDecimal}; {large}->{fromLong}; {code}->{fromInt}");

        Vehicle carRef = vehicles.OfType<Car>().First();
        Vehicle bikeRef = vehicles.OfType<Bike>().First();
        Vehicle truckRef = vehicles.OfType<Truck>().First();
        foreach (Vehicle v in new[] { carRef, bikeRef, truckRef })
        {
            Console.WriteLine($"{v.GetType().Name} runtime rental for 2 days: Rs. {v.CalculateRental(2):N2}");
        }

        if (carRef is Car car) Console.WriteLine($"Downcast Car seats: {car.NumberOfSeats}");
        if (bikeRef is Bike bike) Console.WriteLine($"Downcast Bike mileage: {bike.Mileage}");
        if (truckRef is Truck truck) Console.WriteLine($"Downcast Truck capacity: {truck.LoadingCapacity}");

        Vehicle.DisplayCompanyDetails();
        Console.WriteLine($"Static GST for Rs. 1000: Rs. {Vehicle.CalculateGST(1000m):N2}");
        Console.WriteLine($"Rental days valid (5): {Vehicle.ValidateRentalDays(5)}");
    }

    private static void AddVehicle()
    {
        Console.WriteLine("Vehicle type: 1.Car  2.Bike  3.Truck");
        if (!ReadInt("Type: ", out int type)) return;
        if (!ReadInt("Vehicle ID: ", out int id)) return;
        Console.Write("Vehicle name: "); string name = Console.ReadLine() ?? "New Vehicle";
        if (!ReadDecimal("Rental price per day: ", out decimal price) || price <= 0) { Console.WriteLine("Price must be positive."); return; }
        Console.Write("Registration number: "); string reg = Console.ReadLine() ?? "NEW-REG";

        Vehicle? vehicle = null;
        if (type == 1)
        {
            if (!ReadInt("Number of seats: ", out int seats)) return;
            Console.Write("Fuel type: "); string fuel = Console.ReadLine() ?? "Petrol";
            Console.Write("AC available (y/n): "); bool ac = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
            vehicle = new Car(id, name, price, reg, seats, fuel, ac);
        }
        else if (type == 2)
        {
            if (!ReadInt("Engine capacity (cc): ", out int cc)) return;
            Console.Write("Helmet available (y/n): "); bool helmet = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
            if (!ReadDecimal("Mileage: ", out decimal mileage)) return;
            vehicle = new Bike(id, name, price, reg, cc, helmet, mileage);
        }
        else if (type == 3)
        {
            if (!ReadDecimal("Loading capacity (tons): ", out decimal capacity)) return;
            if (!ReadInt("Number of wheels: ", out int wheels)) return;
            if (!ReadDecimal("Maximum load (tons): ", out decimal maxLoad)) return;
            vehicle = new Truck(id, name, price, reg, capacity, wheels, maxLoad);
        }
        else { Console.WriteLine("Invalid vehicle type."); return; }

        service.AddVehicle(vehicle);
        Console.WriteLine("Vehicle added successfully.");
    }

    private static void RegisterCustomer()
    {
        Console.Write("Customer name: "); string name = Console.ReadLine() ?? "";
        Console.Write("Email: "); string email = Console.ReadLine() ?? "";
        Console.Write("Phone number: "); string phone = Console.ReadLine() ?? "";
        if (!ReadInt("Age: ", out int age)) return;
        Console.Write("City: "); string city = Console.ReadLine() ?? "";
        var customer = new Customer(name, email, phone, age, city);
        Console.Write("Enter sample 4-digit PIN (not displayed): ");
        customer.SetSamplePin(Console.ReadLine() ?? "");
        service.AddCustomer(customer);
        Console.WriteLine("Customer registered successfully.");
    }

    private static void SearchVehicle()
    {
        Console.WriteLine("Search by 1.ID 2.Name 3.Maximum daily price");
        if (!ReadInt("Choice: ", out int choice)) return;
       if (choice == 1 && ReadInt("Vehicle ID: ", out int id))
{
    Vehicle? byd = service.SearchVehicle(id);

    if (byd != null)
    {
        byd.DisplayVehicleDetails();
    }
    else
    {
        Console.WriteLine("Not found.");
    }
}
else if (choice == 2)
{
    Console.Write("Name: ");
    string name = Console.ReadLine() ?? "";

    Vehicle? found = service.SearchVehicle(name);

    if (found == null)
    {
        Console.WriteLine("Not found.");
    }
    else
    {
        found.DisplayVehicleDetails();
    }
}
        else if (choice == 3 && ReadDecimal("Maximum price: ", out decimal max))
        {
            foreach (Vehicle v in service.SearchVehicle(max)) v.DisplayVehicleDetails();
        }
    }

    private static void BookVehicle()
    {
        if (!ReadInt("Vehicle ID: ", out int id)) return;
        Console.Write("Customer name: "); string name = Console.ReadLine() ?? "";
        if (!ReadInt("Rental days: ", out int days)) return;
        Console.Write("Insurance required? (y/n): "); bool insurance = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
        if (!ReadDecimal("Discount percentage (0 if none): ", out decimal discount)) return;
        service.BookVehicle(vehicleId: id, customerName: name, rentalDays: days,
            insuranceRequired: insurance, discountPercentage: discount);
    }

    private static void ReturnVehicle()
    {
        if (!ReadInt("Booking ID: ", out int bookingId)) return;
        service.ReturnVehicle(bookingId);
    }

    private static void CalculateBillDemo()
    {
        if (!ReadDecimal("Rental price per day: ", out decimal price)) return;
        if (!ReadInt("Rental days: ", out int days)) return;
        if (!Vehicle.ValidateRentalDays(days)) { Console.WriteLine("Rental duration must be 1-30 days."); return; }
        Vehicle.CalculateRentalBill(price, days, out decimal baseAmount, out decimal gst, out decimal final);
        Console.WriteLine($"Base Rental Amount : Rs. {baseAmount:N2}");
        Console.WriteLine($"GST Amount         : Rs. {gst:N2}");
        Console.WriteLine($"Final Rental Amount: Rs. {final:N2}");
    }

    private static bool ReadInt(string prompt, out int value)
    {
        Console.Write(prompt);
        return int.TryParse(Console.ReadLine(), out value);
    }

    private static bool ReadDecimal(string prompt, out decimal value)
    {
        Console.Write(prompt);
        return decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}
