using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using CourierManagement.Models;
using CourierManagement.Services;
using Microsoft.CSharp.RuntimeBinder;

namespace CourierManagement.Utilities;

public static class ConceptDemo
{
    public static void Run()
    {
        Console.WriteLine("===== RECORDS =====");
        Customer customer1 = new(1, "Ravi Kumar", "ravi@example.com", "9876543210", "Vijayawada");
        Customer customer2 = new(1, "Ravi Kumar", "ravi@example.com", "9876543210", "Vijayawada");
        Console.WriteLine($"Customer 1: {customer1.CustomerName}, {customer1.Address}");
        Console.WriteLine($"Customer 2: {customer2.CustomerName}, {customer2.Address}");
        Console.WriteLine($"Record Equality: {customer1 == customer2}");
        Console.WriteLine(customer1.ToString());
        Customer updated = customer1 with { Address = "Hyderabad" };
        Console.WriteLine($"Original Address: {customer1.Address}");
        Console.WriteLine($"Updated Address: {updated.Address}");

        Console.WriteLine("\n===== STRUCTS =====");
        PackageDimensions original = new(50, 40, 30);
        PackageDimensions copy = original;
        copy.Length = 60;
        Console.WriteLine("Original:");
        original.DisplayDimensions();
        Console.WriteLine("Modified copy:");
        copy.DisplayDimensions();
        IMeasurable measurable = original;
        Console.WriteLine($"Volume through interface: {measurable.CalculateVolume()} cm³");

        Console.WriteLine("\n===== EARLY BINDING (OVERLOADING) =====");
        ShipmentService service = new();
        Console.WriteLine($"Weight only: Rs. {service.CalculateCharge(10)}");
        Console.WriteLine($"Weight + distance: Rs. {service.CalculateCharge(10, 100)}");
        Console.WriteLine($"Weight + distance + insurance: Rs. {service.CalculateCharge(10, 100, 100m)}");
        Console.WriteLine("Distance surcharge (Rs. 2/km) is for the overload demo only.");

        Console.WriteLine("\n===== LATE BINDING (OVERRIDING) =====");
        Shipment domestic = new DomesticShipment("SH1001", "Ravi", "Sai", "Vijayawada",
            "Hyderabad", 10, original, 275, "Telangana");
        Shipment international = new InternationalShipment("SH1002", "Ravi", "Sai", "Vijayawada",
            "Dubai", 10, original, "UAE", 300m);
        Shipment express = new ExpressShipment("SH1003", "Ravi", "Sai", "Vijayawada",
            "Hyderabad", 10, original, 275, "Telangana", "High", 24, true);
        Shipment[] shipments = { domestic, international, express };
        foreach (Shipment shipment in shipments)
        {
            Console.WriteLine($"{shipment.GetType().Name}: Rs. {shipment.CalculateDeliveryCharge():0.00}");
            service.BookShipment(shipment);
        }

        Console.WriteLine("\n===== INTERFACE REFERENCES =====");
        DeliveryService delivery = new();
        ITrackable trackable = (ITrackable)international;
        delivery.TrackShipment(trackable);
        IInsurable insurable = (IInsurable)international;
        insurable.DisplayInsuranceDetails();
        Console.WriteLine($"Insurance through service: Rs. {delivery.GetInsuranceCharge(insurable)}");
        IDeliverable deliverable = (IDeliverable)express;
        delivery.UpdateStatus(deliverable, "Delivered");
        delivery.TrackShipment((ITrackable)express);
        service.CancelShipment(domestic.ShipmentId);

        Console.WriteLine("\n===== TUPLES =====");
        var bill = service.CalculateShipmentBill(1000m, 200m, 300m);
        Console.WriteLine($"Subtotal: Rs. {bill.Subtotal}");
        Console.WriteLine($"GST: Rs. {bill.GstAmount}");
        Console.WriteLine($"Final Amount: Rs. {bill.FinalAmount}");
        var (total, delivered, pending, cancelled) = service.GetShipmentStatistics();
        Console.WriteLine($"Total: {total}, Delivered: {delivered}, Pending: {pending}, Cancelled: {cancelled}");
        Console.WriteLine("\nSample Express invoice:");
        service.DisplayInvoice(express);

        Console.WriteLine("\n===== DYNAMIC =====");
        dynamic value = 1001;
        DisplayTrackingInformation(value);
        value = "SH1001";
        DisplayTrackingInformation(value);
        value = international.Tracking;
        DisplayTrackingInformation(value);
        value = true;
        DisplayTrackingInformation(value);
        var fixedType = "SH1001";
        Console.WriteLine($"var is inferred once as {fixedType.GetType().Name}; dynamic can change types.");
        try
        {
            Console.WriteLine(value.NonExistentMember);
        }
        catch (RuntimeBinderException ex)
        {
            Console.WriteLine($"Handled runtime binding error: {ex.GetType().Name}");
        }
        finally
        {
            Console.WriteLine("Dynamic operation completed.");
        }

        Console.WriteLine("\n===== CONTROLLED EXCEPTION EXAMPLES =====");
        ShowException("Invalid number", () => { _ = double.Parse("abc"); });
        ShowException("Number overflow", () => { _ = int.Parse("999999999999999999999"); });
        ShowException("Division by zero", () => { int divisor = 0; _ = 500 / divisor; });
        ShowException("Null shipment", () => { Shipment? none = null; _ = none!.ShipmentId; });
        ShowException("Invalid index", () => { int[] numbers = { 1 }; _ = numbers[5]; });
        ShowException("Missing report file", () =>
        {
            string path = Path.Combine(Path.GetTempPath(), $"shipment-report-{Guid.NewGuid()}.txt");
            _ = File.ReadAllText(path);
        });
        ShowException("Invalid argument", () => { throw new ArgumentException("Distance cannot be negative.", "distance"); });
        ShowException("Invalid weight", () => ShipmentService.ValidateWeight(-10));
        ShowException("Invalid destination", () => ShipmentService.ValidateDestination("Vijayawada", "Vijayawada"));
        ShowException("Missing shipment", () => service.FindShipment("SH9999"));

        ShipmentService fullService = new();
        for (int i = 0; i < ShipmentService.DailyBookingLimit; i++)
            fullService.BookShipment(CreateTestShipment(fullService));
        ShowException("Daily booking limit", () => fullService.BookShipment(CreateTestShipment(fullService)));
    }

    public static void DisplayTrackingInformation(dynamic value)
    {
        Console.WriteLine($"Value: {value} | Runtime type: {value.GetType().Name}");
    }

    internal static DomesticShipment CreateTestShipment(ShipmentService service)
        => new(service.GetNextShipmentId(), "Ravi", "Sai", "Vijayawada", "Hyderabad",
            10, new PackageDimensions(50, 40, 30), 275, "Telangana");

    private static void ShowException(string title, Action action)
    {
        Console.WriteLine($"\n{title}");
        try
        {
            action();
        }
        catch (FormatException) { Console.WriteLine("Enter a valid numeric value. (FormatException)"); }
        catch (OverflowException) { Console.WriteLine("Number is outside the allowed datatype range. (OverflowException)"); }
        catch (DivideByZeroException) { Console.WriteLine("Cannot divide by zero. (DivideByZeroException)"); }
        catch (NullReferenceException) { Console.WriteLine("Shipment was not initialized. (NullReferenceException)"); }
        catch (IndexOutOfRangeException) { Console.WriteLine("Array index is invalid. (IndexOutOfRangeException)"); }
        catch (FileNotFoundException) { Console.WriteLine("Shipment report was not found. (FileNotFoundException)"); }
        catch (ArgumentException ex) when (ex.ParamName == "distance")
        {
            Console.WriteLine($"ArgumentException caught with exception filter: {ex.Message}");
        }
        catch (ArgumentException ex) { InputHelper.ShowError(ex); }
        catch (InvalidWeightException ex) { InputHelper.ShowError(ex); }
        catch (ShipmentNotFoundException ex) { InputHelper.ShowError(ex); }
        catch (InvalidDestinationException ex) { InputHelper.ShowError(ex); }
        catch (DeliveryLimitExceededException ex) { InputHelper.ShowError(ex); }
        finally
        {
            Console.WriteLine("Operation completed.");
        }
    }
}
