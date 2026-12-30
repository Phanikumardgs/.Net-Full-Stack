using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Utilities;

namespace CourierManagement;

public class Program
{
    private static readonly ShipmentService shipmentService = new();
    private static readonly DeliveryService deliveryService = new();

    public static int Main(string[] args)
    {
        if (args.Length > 0)
        {
            switch (args[0])
            {
                case "--demo":
                    ConceptDemo.Run();
                    return 0;
                case "--test":
                    return ProjectTests.Run();
                default:
                    Console.WriteLine("Use no argument for the menu, --demo for concepts, or --test for tests.");
                    return 1;
            }
        }

        while (true)
        {
            try
            {
                ShowMenu();
                int choice = InputHelper.ReadInt("Enter your choice: ", 1, 12);
                Console.WriteLine();
                switch (choice)
                {
                    case 1: RegisterCustomer(); break;
                    case 2: BookShipment("Domestic"); break;
                    case 3: BookShipment("International"); break;
                    case 4: BookShipment("Express"); break;
                    case 5: shipmentService.DisplayAllShipments(); break;
                    case 6: TrackShipment(); break;
                    case 7: CalculateDeliveryCharges(); break;
                    case 8: CalculatePackageDimensions(); break;
                    case 9: UpdateDeliveryStatus(); break;
                    case 10: CancelShipment(); break;
                    case 11: DisplayStatistics(); break;
                    case 12:
                        Console.WriteLine("Thank you for using Courier and Logistics System!");
                        return 0;
                }
            }
            catch (EndOfStreamException)
            {
                return 0; // End of redirected input; exit instead of retrying forever.
            }
            catch (InvalidWeightException ex) { InputHelper.ShowError(ex); }
            catch (ShipmentNotFoundException ex) { InputHelper.ShowError(ex); }
            catch (InvalidDestinationException ex) { InputHelper.ShowError(ex); }
            catch (DeliveryLimitExceededException ex) { InputHelper.ShowError(ex); }
            catch (FormatException) { Console.WriteLine("Invalid input format."); }
            catch (OverflowException) { Console.WriteLine("The entered number is too large."); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
            catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
            finally
            {
                Console.WriteLine("\nOperation completed.");
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine("1. Register Customer");
        Console.WriteLine("2. Book Domestic Shipment");
        Console.WriteLine("3. Book International Shipment");
        Console.WriteLine("4. Book Express Shipment");
        Console.WriteLine("5. Display All Shipments");
        Console.WriteLine("6. Track Shipment");
        Console.WriteLine("7. Calculate Delivery Charges");
        Console.WriteLine("8. Calculate Package Dimensions");
        Console.WriteLine("9. Update Delivery Status");
        Console.WriteLine("10. Cancel Shipment");
        Console.WriteLine("11. Display Shipment Statistics");
        Console.WriteLine("12. Exit");
    }

    private static void RegisterCustomer()
    {
        string name = InputHelper.ReadRequired("Enter Customer Name: ");
        string email = InputHelper.ReadRequired("Enter Email: ");
        string phone = InputHelper.ReadRequired("Enter Phone Number: ");
        string address = InputHelper.ReadRequired("Enter Address: ");

        Customer customer = shipmentService.RegisterCustomer(name, email, phone, address);
        Console.WriteLine("Customer registered successfully!");
        Console.WriteLine(customer.ToString());
    }

    private static void BookShipment(string type)
    {
        Console.WriteLine($"BOOK {type.ToUpperInvariant()} SHIPMENT");
        string sender = InputHelper.ReadRequired("Enter Sender Name: ");
        string receiver = InputHelper.ReadRequired("Enter Receiver Name: ");
        string source = InputHelper.ReadRequired("Enter Source: ");
        string destination = InputHelper.ReadDestination(source);
        double weight = InputHelper.ReadWeight();
        Console.WriteLine("\nEnter Package Dimensions:");
        PackageDimensions dimensions = InputHelper.ReadDimensions();
        string id = shipmentService.GetNextShipmentId();

        // A base-class reference can refer to any derived shipment.
        Shipment shipment = CreateShipment(type, id, sender, receiver, source, destination, weight, dimensions);
        shipmentService.BookShipment(shipment);

        Console.WriteLine("\n========================================");
        Console.WriteLine("SHIPMENT BOOKING DETAILS");
        shipment.DisplayShipmentDetails();
        shipmentService.DisplayInvoice(shipment);
        Console.WriteLine("Shipment Booked Successfully!");
    }

    private static Shipment CreateShipment(string type, string id, string sender, string receiver,
        string source, string destination, double weight, PackageDimensions dimensions)
    {
        if (type == "International")
        {
            string country = InputHelper.ReadRequired("Enter Destination Country: ");
            decimal customs = InputHelper.ReadMoney("Enter Customs Charge (Rs.): ");
            bool insured = InputHelper.ReadYesNo("Add insurance for Rs. 100? (y/n): ");
            return new InternationalShipment(id, sender, receiver, source, destination, weight, dimensions,
                country, customs, insured);
        }

        double distance = InputHelper.ReadDouble("Enter Distance (km): ", 0.01, 100000);
        string state = InputHelper.ReadRequired("Enter Destination State: ");

        if (type == "Express")
        {
            string priority = InputHelper.ReadRequired("Enter Priority Level (High/Urgent): ");
            int hours = InputHelper.ReadInt("Enter Expected Delivery Hours: ", 1, 168);
            bool insured = InputHelper.ReadYesNo("Add insurance for Rs. 100? (y/n): ");
            return new ExpressShipment(id, sender, receiver, source, destination, weight, dimensions,
                distance, state, priority, hours, insured);
        }
        return new DomesticShipment(id, sender, receiver, source, destination, weight, dimensions, distance, state);
    }

    private static void TrackShipment()
    {
        Shipment shipment = shipmentService.FindShipment(InputHelper.ReadRequired("Enter Shipment ID: "));
        if (shipment is ITrackable trackable)
            deliveryService.TrackShipment(trackable);
        else
            shipment.DisplayTracking();
    }

    private static void CalculateDeliveryCharges()
    {
        Console.WriteLine("1. Domestic  2. International  3. Express");
        int choice = InputHelper.ReadInt("Select Shipment Type: ", 1, 3);
        double weight = InputHelper.ReadWeight();
        PackageDimensions dimensions = new(10, 10, 10);
        Shipment shipment;

        // Temporary object for a quotation; not added to the shipment array.
        if (choice == 1)
            shipment = new DomesticShipment("QUOTE", "Sender", "Receiver", "Source", "Destination",
                weight, dimensions, 0, "State");
        else if (choice == 2)
        {
            decimal customs = InputHelper.ReadMoney("Enter Customs Charge (Rs.): ");
            bool insured = InputHelper.ReadYesNo("Add insurance for Rs. 100? (y/n): ");
            shipment = new InternationalShipment("QUOTE", "Sender", "Receiver", "Source", "Destination",
                weight, dimensions, "Country", customs, insured);
        }
        else
        {
            bool insured = InputHelper.ReadYesNo("Add insurance for Rs. 100? (y/n): ");
            shipment = new ExpressShipment("QUOTE", "Sender", "Receiver", "Source", "Destination",
                weight, dimensions, 0, "State", "High", 24, insured);
        }
        shipmentService.DisplayInvoice(shipment);
        Console.WriteLine("Estimate only. No shipment booked.");
    }

    private static void CalculatePackageDimensions()
    {
        PackageDimensions dimensions = InputHelper.ReadDimensions();
        IMeasurable measurable = dimensions;
        measurable.DisplayDimensions();
    }

    private static void UpdateDeliveryStatus()
    {
        Shipment shipment = shipmentService.FindShipment(InputHelper.ReadRequired("Enter Shipment ID: "));
        if (shipment.DeliveryStatus is "Delivered" or "Cancelled")
            throw new ArgumentException("A delivered or cancelled shipment cannot be changed.");

        Console.WriteLine("1. Booked");
        Console.WriteLine("2. In Transit");
        Console.WriteLine("3. Out for Delivery");
        Console.WriteLine("4. Delivered");
        string[] statuses = { "Booked", "In Transit", "Out for Delivery", "Delivered" };
        string status = statuses[InputHelper.ReadInt("Select Status: ", 1, 4) - 1];

        string? location = null;
        if (status == "In Transit" || status == "Out for Delivery")
            location = InputHelper.ReadRequired("Enter Current Location: ");

        if (shipment is IDeliverable deliverable)
            deliveryService.UpdateStatus(deliverable, status);
        else
            shipment.UpdateDeliveryStatus(status);

        if (location != null)
            shipment.UpdateLocation(location);

        Console.WriteLine("Delivery status updated successfully.");
        shipment.DisplayTracking();
    }

    private static void CancelShipment()
    {
        string id = InputHelper.ReadRequired("Enter Shipment ID: ");
        shipmentService.CancelShipment(id);
        Console.WriteLine("Shipment cancelled successfully.");
    }

    private static void DisplayStatistics()
    {
        var stats = shipmentService.GetShipmentStatistics();
        Console.WriteLine($"Total Shipments     : {stats.TotalShipments}");
        Console.WriteLine($"Delivered Shipments : {stats.DeliveredShipments}");
        Console.WriteLine($"Pending Shipments   : {stats.PendingShipments}");
        Console.WriteLine($"Cancelled Shipments : {stats.CancelledShipments}");

        // Tuple deconstruction.
        var (total, delivered, pending, cancelled) = stats;
        Console.WriteLine($"Verification: {delivered} delivered + {pending} pending + {cancelled} cancelled = {total} total.");
    }
}
