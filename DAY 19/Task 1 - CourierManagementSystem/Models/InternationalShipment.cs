using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public class InternationalShipment : Shipment, ITrackable, IInsurable, IDeliverable
{
    public const decimal RatePerKg = 500m;
    public string DestinationCountry { get; }
    public decimal CustomsCharge { get; }
    public decimal InternationalShippingCharge => (decimal)Weight * RatePerKg;
    public bool IsInsured { get; }

    public InternationalShipment(string id, string sender, string receiver, string source,
        string destination, double weight, PackageDimensions dimensions,
        string country, decimal customsCharge, bool isInsured = true)
        : base(id, sender, receiver, source, destination, weight, dimensions)
    {
        DestinationCountry = country;
        CustomsCharge = customsCharge;
        IsInsured = isInsured;
    }

    public override decimal CalculateDeliveryCharge() => InternationalShippingCharge + CustomsCharge;

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();
        Console.WriteLine($"Country         : {DestinationCountry}");
        Console.WriteLine($"Customs Charge  : Rs. {CustomsCharge:0.00}");
        DisplayInsuranceDetails();
    }

    public void TrackShipment() => DisplayTracking();

    public string GetCurrentLocation() => Tracking.CurrentLocation;

    public decimal CalculateInsurance() => IsInsured ? 100m : 0m;

    public void DisplayInsuranceDetails()
        => Console.WriteLine($"Insurance Charge: Rs. {CalculateInsurance():0.00}");

    public void DeliverShipment() => UpdateDeliveryStatus("Delivered");

    public override void UpdateDeliveryStatus(string status) => base.UpdateDeliveryStatus(status);
}
