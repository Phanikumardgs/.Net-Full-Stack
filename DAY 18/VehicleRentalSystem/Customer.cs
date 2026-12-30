namespace VehicleRentalSystem;

public class Customer
{
    private string customerPin = "";
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public string PhoneNumber { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    // Write-only property: PIN is validated and never exposed or printed.
    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 && value.All(char.IsDigit))
                customerPin = value;
            else
                Console.WriteLine("Invalid PIN. It must contain exactly four digits.");
        }
    }

    public Customer(string customerName, string email, string phoneNumber, int age, string city)
    {
        CustomerName = customerName;
        CustomerEmail = email;
        PhoneNumber = phoneNumber;
        Age = age;
        City = city;
    }

    public void SetSamplePin(string pin) => CustomerPin = pin;
    public void Display() => Console.WriteLine($"{CustomerName} | {CustomerEmail} | {PhoneNumber} | {Age} | {City}");
}
