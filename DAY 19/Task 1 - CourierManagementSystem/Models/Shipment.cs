namespace CourierManagement.Models;

public class Shipment
{
    public string ShipmentId { get; }
    public string SenderName { get; }
    public string ReceiverName { get; }
    public string Source { get; }
    public string Destination { get; }
    public double Weight { get; }
    public DateTime BookingDate { get; }
    public string DeliveryStatus { get; private set; } = "Booked";
    public PackageDimensions Dimensions { get; }
    public TrackingDetails Tracking { get; private set; }

    public Shipment(string shipmentId, string senderName, string receiverName,
        string source, string destination, double weight, PackageDimensions dimensions)
    {
        ShipmentId = shipmentId;
        SenderName = senderName;
        ReceiverName = receiverName;
        Source = source;
        Destination = destination;
        Weight = weight;
        Dimensions = dimensions;
        BookingDate = DateTime.Now;
        Tracking = new TrackingDetails(shipmentId, source, DeliveryStatus, BookingDate);
    }

    public virtual decimal CalculateDeliveryCharge() => (decimal)Weight * 50m;

    public virtual void DisplayShipmentDetails()
    {
        Console.WriteLine($"Shipment ID     : {ShipmentId}");
        Console.WriteLine($"Sender Name     : {SenderName}");
        Console.WriteLine($"Receiver Name   : {ReceiverName}");
        Console.WriteLine($"Shipment Type   : {GetType().Name.Replace("Shipment", "")}");
        Console.WriteLine($"Source          : {Source}");
        Console.WriteLine($"Destination     : {Destination}");
        Console.WriteLine($"Package Weight  : {Weight:0.##} kg");
        Console.WriteLine($"Booking Date    : {BookingDate:g}");
        Console.WriteLine($"Delivery Status : {DeliveryStatus}");
        Dimensions.DisplayDimensions();
    }

    public virtual void UpdateDeliveryStatus(string status)
    {
        string[] validStatuses = { "Booked", "In Transit", "Out for Delivery", "Delivered", "Cancelled" };
        if (!Array.Exists(validStatuses, item => item == status))
            throw new ArgumentException("Invalid delivery status.");

        if (DeliveryStatus == "Delivered" || DeliveryStatus == "Cancelled")
            throw new ArgumentException("A delivered or cancelled shipment cannot be changed.");

        DeliveryStatus = status;
        string location = status == "Delivered" ? Destination : Tracking.CurrentLocation;
        Tracking = Tracking with { DeliveryStatus = status, CurrentLocation = location, UpdatedDate = DateTime.Now };
    }

    public void UpdateLocation(string location)
    {
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Current location cannot be empty.");
        if (DeliveryStatus == "Delivered" || DeliveryStatus == "Cancelled")
            throw new ArgumentException("A completed shipment's location cannot be changed.");

        Tracking = Tracking with { CurrentLocation = location, UpdatedDate = DateTime.Now };
    }

    public void DisplayTracking()
    {
        Console.WriteLine($"Tracking ID      : {Tracking.TrackingId}");
        Console.WriteLine($"Current Location : {Tracking.CurrentLocation}");
        Console.WriteLine($"Delivery Status  : {Tracking.DeliveryStatus}");
        Console.WriteLine($"Updated Date     : {Tracking.UpdatedDate:g}");
    }
}
