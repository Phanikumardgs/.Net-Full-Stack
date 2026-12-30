namespace VehicleRentalSystem;

public class RentalConfiguration
{
    public decimal DefaultDiscount { get; private set; }
    public decimal HelmetCharge { get; private set; }
    public decimal InsuranceCharge { get; private set; }

    private RentalConfiguration()
    {
        DefaultDiscount = 0m;
        HelmetCharge = 100m;
        InsuranceCharge = 500m;
    }

    public static RentalConfiguration Create() => new RentalConfiguration();
}
