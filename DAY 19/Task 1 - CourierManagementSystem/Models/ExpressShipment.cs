using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class ExpressShipment : DomesticShipment, ITrackable, IDeliverable, IInsurable
{
    public const decimal ExpressFee = 200m;
    public string PriorityLevel { get; }
    public int ExpectedDeliveryHours { get; }
    public bool IsInsured { get; }

    public ExpressShipment(string id, string sender, string receiver, string source,
        string destination, double weight, PackageDimensions dimensions, double distance,
        string state, string priorityLevel, int expectedDeliveryHours, bool isInsured = false)
        : base(id, sender, receiver, source, destination, weight, dimensions, distance, state)
    {
        PriorityLevel = priorityLevel;
        ExpectedDeliveryHours = expectedDeliveryHours;
        IsInsured = isInsured;
    }

    public override decimal CalculateDeliveryCharge() => base.CalculateDeliveryCharge() + ExpressFee;

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();
        Console.WriteLine($"Priority Level  : {PriorityLevel}");
        Console.WriteLine($"Delivery Hours  : {ExpectedDeliveryHours}");
        DisplayInsuranceDetails();
    }

    public void TrackShipment() => DisplayTracking();

    public string GetCurrentLocation() => Tracking.CurrentLocation;

    public void DeliverShipment() => UpdateDeliveryStatus("Delivered");

    public override void UpdateDeliveryStatus(string status) => base.UpdateDeliveryStatus(status);

    // Optional insurance is also supported for Express to match the sample invoice.
    public decimal CalculateInsurance() => IsInsured ? 100m : 0m;

    public void DisplayInsuranceDetails()
        => Console.WriteLine($"Insurance Charge: Rs. {CalculateInsurance():0.00}");
}
