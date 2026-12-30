using CourierManagement.Interfaces;

namespace CourierManagement.Services;

// Interface parameters allow this service to work with different shipment classes.
public class DeliveryService
{
    public void TrackShipment(ITrackable shipment)
    {
        shipment.TrackShipment();
        Console.WriteLine($"Location from interface: {shipment.GetCurrentLocation()}");
    }

    public decimal GetInsuranceCharge(IInsurable shipment) => shipment.CalculateInsurance();

    public void UpdateStatus(IDeliverable shipment, string status)
    {
        if (status == "Delivered")
            shipment.DeliverShipment();
        else
            shipment.UpdateDeliveryStatus(status);
    }
}
