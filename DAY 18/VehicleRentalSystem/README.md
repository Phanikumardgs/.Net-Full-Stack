# Vehicle Rental Management System

Console-based C# project demonstrating classes, inheritance, constructors, constructor chaining, properties, method parameters, overloading, overriding, polymorphism, and type casting.

## Requirements
- .NET 10 SDK
- Windows, macOS, or Linux terminal

## Run
Open a terminal in this folder:

```bash
dotnet restore
dotnet build
dotnet run
```

The project targets `net10.0` to match a .NET 10 runtime installation. If your installed SDK is .NET 8, change `net10.0` to `net8.0` in `VehicleRentalSystem.csproj` and install the matching .NET 8 runtime to run it.

## Files
- `Vehicle.cs`: base class, shared/static data, constructors, properties and common methods
- `Car.cs`, `Bike.cs`, `Truck.cs`: derived classes and overridden methods
- `Customer.cs`: customer details and write-only PIN property
- `Rental.cs`: booking record
- `RentalService.cs`: searching, booking, returning, overloaded methods and billing
- `RentalConfiguration.cs`: private constructor and static factory method
- `Program.cs`: sample data, concept demonstrations and menu

## Sample customer records
- Ravi Kumar — ravi@example.com — 9876543210
- Priya Sharma — priya@example.com — 9876501234

## Notes
- The PIN is validated but never displayed.
- Rental totals use `decimal`.
- The seeded data contains two cars, two bikes, and two trucks.
- Vehicle subclass rental calculations add their fixed type-specific charges. Optional insurance is an additional charge for non-car bookings; the car's overridden rental calculation already includes its fixed insurance charge.
