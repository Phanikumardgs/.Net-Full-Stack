namespace CourierManagement.Models;

public class DomesticShipment : Shipment
{
    public const decimal RatePerKg = 50m;
    public double Distance { get; }
    public string State { get; }

    public DomesticShipment(string id, string sender, string receiver, string source,
        string destination, double weight, PackageDimensions dimensions, double distance, string state)
        : base(id, sender, receiver, source, destination, weight, dimensions)
    {
        Distance = distance;
        State = state;
    }

    public override decimal CalculateDeliveryCharge() => (decimal)Weight * RatePerKg;

    public override void DisplayShipmentDetails()
    {
        base.DisplayShipmentDetails();
        Console.WriteLine($"Distance        : {Distance:0.##} km");
        Console.WriteLine($"State           : {State}");
    }
}
