using CourierManagement.Exceptions;
using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services;

public class ShipmentService
{
    private readonly Shipment?[] shipments = new Shipment?[1000];
    private readonly Customer?[] customers = new Customer?[100];
    private int shipmentCount;
    private int customerCount;

    public const int DailyBookingLimit = 20;
    public const decimal GstRate = 0.18m;

    public ShipmentService()
    {
        RegisterCustomer("Ravi Kumar", "ravi@example.com", "9876543210", "Vijayawada");
        RegisterCustomer("Sai Kumar", "sai@example.com", "9876543211", "Hyderabad");
    }

    public Customer RegisterCustomer(string name, string email, string phone, string address)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address)
            || string.IsNullOrWhiteSpace(email) || !email.Contains('@')
            || phone.Length != 10 || !phone.All(char.IsDigit))
            throw new ArgumentException("Enter a name, valid email, 10-digit phone and address.");

        if (customerCount == customers.Length)
            throw new InvalidOperationException("Customer storage is full.");

        Customer customer = new(customerCount + 1, name, email, phone, address);
        customers[customerCount++] = customer;
        return customer;
    }

    public void DisplayCustomers()
    {
        for (int i = 0; i < customerCount; i++)
            Console.WriteLine(customers[i]);
    }

    public string GetNextShipmentId() => $"SH{1001 + shipmentCount}";

    public static void ValidateWeight(double weight)
    {
        if (!double.IsFinite(weight) || weight <= 0 || weight > 50)
            throw new InvalidWeightException("Package weight must be greater than 0 and not exceed 50 kg.");
    }

    public static void ValidateDestination(string source, string destination)
    {
        if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination)
            || source.Trim().Equals(destination.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDestinationException("Please provide a valid shipment destination.");
    }

    public void BookShipment(Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ValidateWeight(shipment.Weight);
        ValidateDestination(shipment.Source, shipment.Destination);

        int todayCount = 0;
        for (int i = 0; i < shipmentCount; i++)
            if (shipments[i]!.BookingDate.Date == DateTime.Today)
                todayCount++;

        if (todayCount >= DailyBookingLimit)
            throw new DeliveryLimitExceededException("Daily shipment booking limit exceeded.");

        if (shipmentCount == shipments.Length)
            throw new InvalidOperationException("Shipment storage is full.");

        if (shipment.ShipmentId != GetNextShipmentId())
            throw new ArgumentException("Use the next generated shipment ID.");

        shipments[shipmentCount++] = shipment;
    }

    public Shipment FindShipment(string id)
    {
        for (int i = 0; i < shipmentCount; i++)
            if (shipments[i]!.ShipmentId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase))
                return shipments[i]!;

        throw new ShipmentNotFoundException("Shipment not found. Please enter a valid shipment ID.");
    }

    public void DisplayAllShipments()
    {
        if (shipmentCount == 0)
            Console.WriteLine("No shipments booked yet.");

        for (int i = 0; i < shipmentCount; i++)
        {
            Console.WriteLine("----------------------------------------");
            shipments[i]!.DisplayShipmentDetails();
            Console.WriteLine($"Delivery Charge : Rs. {shipments[i]!.CalculateDeliveryCharge():0.00}");
        }
    }

    public void CancelShipment(string id)
    {
        FindShipment(id).UpdateDeliveryStatus("Cancelled");
    }

    // Overloads demonstrate compile-time binding; distance surcharge is illustrative only.
    public decimal CalculateCharge(double weight)
    {
        ValidateWeight(weight);
        return (decimal)weight * DomesticShipment.RatePerKg;
    }

    public decimal CalculateCharge(double weight, double distance)
    {
        if (!double.IsFinite(distance) || distance < 0)
            throw new ArgumentException("Distance must not be negative.");
        return CalculateCharge(weight) + (decimal)distance * 2m;
    }

    public decimal CalculateCharge(double weight, double distance, decimal insuranceCharge)
    {
        if (insuranceCharge < 0)
            throw new ArgumentException("Insurance charge cannot be negative.");
        return CalculateCharge(weight, distance) + insuranceCharge;
    }

    public (decimal Subtotal, decimal GstAmount, decimal FinalAmount) CalculateShipmentBill(
        decimal deliveryCharge, decimal insuranceCharge, decimal customsCharge)
    {
        if (deliveryCharge < 0 || insuranceCharge < 0 || customsCharge < 0)
            throw new ArgumentException("Charges cannot be negative.");

        decimal subtotal = deliveryCharge + insuranceCharge + customsCharge;
        decimal gst = Math.Round(subtotal * GstRate, 2, MidpointRounding.AwayFromZero);
        return (subtotal, gst, subtotal + gst);
    }

    public (int TotalShipments, int DeliveredShipments, int PendingShipments, int CancelledShipments)
        GetShipmentStatistics()
    {
        int delivered = 0, pending = 0, cancelled = 0;
        for (int i = 0; i < shipmentCount; i++)
        {
            switch (shipments[i]!.DeliveryStatus)
            {
                case "Delivered": delivered++; break;
                case "Cancelled": cancelled++; break;
                default: pending++; break;
            }
        }
        return (shipmentCount, delivered, pending, cancelled);
    }

    public decimal DisplayInvoice(Shipment shipment)
    {
        decimal customs = shipment is InternationalShipment international ? international.CustomsCharge : 0m;
        decimal express = shipment is ExpressShipment ? ExpressShipment.ExpressFee : 0m;
        decimal insurance = shipment is IInsurable insurable
            ? new DeliveryService().GetInsuranceCharge(insurable) : 0m;
        // International delivery charge already includes customs. Subtract it once
        // before passing separate amounts to the tuple method to avoid double billing.
        decimal delivery = shipment.CalculateDeliveryCharge() - customs;
        var bill = CalculateShipmentBill(delivery, insurance, customs);

        Console.WriteLine("\n========================================");
        Console.WriteLine("SHIPMENT INVOICE");
        Console.WriteLine($"Base Delivery Charge : Rs. {delivery - express:0.00}");
        if (shipment is ExpressShipment)
            Console.WriteLine($"Express Charge       : Rs. {express:0.00}");
        if (shipment is InternationalShipment)
            Console.WriteLine($"Customs Charge       : Rs. {customs:0.00}");
        Console.WriteLine($"Insurance Charge     : Rs. {insurance:0.00}");
        Console.WriteLine($"Subtotal             : Rs. {bill.Subtotal:0.00}");
        Console.WriteLine($"GST (18%)            : Rs. {bill.GstAmount:0.00}");
        Console.WriteLine($"Final Amount         : Rs. {bill.FinalAmount:0.00}");
        Console.WriteLine("========================================");
        return bill.FinalAmount;
    }
}
