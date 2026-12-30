namespace VehicleRentalSystem;

public class Rental
{
    public int BookingId { get; }
    public Vehicle Vehicle { get; }
    public Customer Customer { get; }
    public int RentalDays { get; }
    public decimal BaseAmount { get; }
    public decimal AdditionalCharges { get; }
    public decimal Discount { get; }
    public decimal GST { get; }
    public decimal FinalAmount { get; }
    public bool IsReturned { get; private set; }

    public Rental(int bookingId, Vehicle vehicle, Customer customer, int days,
        decimal baseAmount, decimal additionalCharges, decimal discount, decimal gst, decimal finalAmount)
    {
        BookingId = bookingId;
        Vehicle = vehicle;
        Customer = customer;
        RentalDays = days;
        BaseAmount = baseAmount;
        AdditionalCharges = additionalCharges;
        Discount = discount;
        GST = gst;
        FinalAmount = finalAmount;
    }

    public void MarkReturned() => IsReturned = true;

    public void Display()
    {
        Console.WriteLine($"Booking #{BookingId} | {Customer.CustomerName} | {Vehicle.VehicleName} | {RentalDays} day(s) | Rs. {FinalAmount:N2} | {(IsReturned ? "Returned" : "Active")}");
    }
}
