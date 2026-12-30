using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using CourierManagement.Models;
using CourierManagement.Services;

namespace CourierManagement.Utilities;

// Simple self-tests without any external test packages.
public static class ProjectTests
{
    private static int passed;
    private static int failed;

    public static int Run()
    {
        ShipmentService service = new();
        PackageDimensions dimensions = new(50, 40, 30);
        Shipment domestic = ConceptDemo.CreateTestShipment(service);
        Check("Domestic rate", () => domestic.CalculateDeliveryCharge() == 500m);
        service.BookShipment(domestic);

        Shipment international = new InternationalShipment(service.GetNextShipmentId(), "Ravi", "Sai",
            "Vijayawada", "Dubai", 10, dimensions, "UAE", 300m, true);
        Check("International rate", () => international.CalculateDeliveryCharge() == 5300m);
        service.BookShipment(international);

        Shipment express = new ExpressShipment(service.GetNextShipmentId(), "Ravi", "Sai",
            "Vijayawada", "Hyderabad", 10, dimensions, 275, "Telangana", "High", 24, true);
        Check("Express rate", () => express.CalculateDeliveryCharge() == 700m);
        Check("Express sample invoice", () => service.DisplayInvoice(express) == 944m);
        Check("International customs counted once", () => service.DisplayInvoice(international) == 6372m);
        service.BookShipment(express);

        Check("Named bill tuple", () => service.CalculateShipmentBill(1000m, 200m, 300m) == (1500m, 270m, 1770m));
        Check("Package volume", () => dimensions.CalculateVolume() == 60000);
        Check("Volumetric weight", () => dimensions.CalculateVolumetricWeight() == 12);
        Check("Struct copying", () =>
        {
            PackageDimensions copy = dimensions;
            copy.Length = 60;
            return dimensions.Length == 50 && copy.Length == 60;
        });
        Check("Record equality and with expression", () =>
        {
            Customer a = new(1, "Ravi", "ravi@example.com", "9876543210", "Vijayawada");
            Customer b = new(1, "Ravi", "ravi@example.com", "9876543210", "Vijayawada");
            Customer c = a with { Address = "Hyderabad" };
            return a == b && a.Address == "Vijayawada" && c.Address == "Hyderabad";
        });
        Check("Overloads", () => service.CalculateCharge(10) == 500m
            && service.CalculateCharge(10, 100) == 700m && service.CalculateCharge(10, 100, 100m) == 800m);
        Check("Tracking ID and unique booking IDs", () =>
            service.FindShipment("sh1002") == international && domestic.ShipmentId == "SH1001"
            && express.ShipmentId == "SH1003");
        Check("Registration after two samples", () =>
            service.RegisterCustomer("Asha", "asha@example.com", "9876543212", "Guntur").CustomerId == 3);
        Check("Status and location", () =>
        {
            express.UpdateDeliveryStatus("In Transit");
            express.UpdateLocation("Guntur");
            return express.Tracking.CurrentLocation == "Guntur" && express.Tracking.DeliveryStatus == "In Transit";
        });
        Check("Delivery through interface", () =>
        {
            new DeliveryService().UpdateStatus((IDeliverable)express, "Delivered");
            return express.DeliveryStatus == "Delivered" && express.Tracking.CurrentLocation == "Hyderabad";
        });
        service.CancelShipment(domestic.ShipmentId);
        Check("Shipment statistics", () => service.GetShipmentStatistics() == (3, 1, 1, 1));
        Check("Invalid weights", () => Throws<InvalidWeightException>(() => ShipmentService.ValidateWeight(0))
            && Throws<InvalidWeightException>(() => ShipmentService.ValidateWeight(-1))
            && Throws<InvalidWeightException>(() => ShipmentService.ValidateWeight(51))
            && Throws<InvalidWeightException>(() => ShipmentService.ValidateWeight(double.NaN)));
        Check("Invalid destination", () => Throws<InvalidDestinationException>(() =>
            ShipmentService.ValidateDestination("Vijayawada", " vijayawada "))
            && Throws<InvalidDestinationException>(() => ShipmentService.ValidateDestination("A", "")));
        Check("Unknown ID", () => Throws<ShipmentNotFoundException>(() => service.FindShipment("SH9999")));
        Check("Cannot cancel delivered shipment", () => Throws<ArgumentException>(() => service.CancelShipment(express.ShipmentId)));

        ShipmentService daily = new();
        for (int i = 0; i < 20; i++)
            daily.BookShipment(ConceptDemo.CreateTestShipment(daily));
        Check("21st shipment rejected", () => Throws<DeliveryLimitExceededException>(() =>
            daily.BookShipment(ConceptDemo.CreateTestShipment(daily))) && daily.GetShipmentStatistics().TotalShipments == 20);

        Console.WriteLine($"\nTests: {passed} passed, {failed} failed.");
        return failed == 0 ? 0 : 1;
    }

    private static void Check(string name, Func<bool> test)
    {
        try
        {
            if (!test())
                throw new Exception("Unexpected result.");
            passed++;
            Console.WriteLine($"PASS: {name}");
        }
        catch (Exception ex)
        {
            failed++;
            Console.WriteLine($"FAIL: {name} - {ex.Message}");
        }
    }

    private static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return true; }
        return false;
    }
}
