# Courier and Logistics Management System

A simple C# console project for students. It uses arrays and the concepts in the supplied assignment, with no database, external API, or NuGet package.

## Requirements

- .NET 8 SDK (not just .NET Runtime)
- VS Code, Visual Studio, or a terminal

## How to run (Windows PowerShell)

1. Extract the ZIP.
2. Open the extracted `CourierManagementSystem` folder in VS Code or Visual Studio.
3. Open a terminal in that folder and run:

```powershell
dotnet --version
dotnet build
dotnet run
```

To open in Visual Studio, double-click `CourierManagementSystem.csproj` and press Ctrl+F5.

### Demonstrate class concepts

The main program keeps the exact 12-option assignment menu. These optional command-line modes demonstrate concepts without adding menu options:

```powershell
dotnet run -- --demo
dotnet run -- --test
```

- `--demo`: records, structs, overloads, overriding, interface references, tuples, dynamic and all required controlled exception cases.
- `--test`: simple in-project checks for billing, tracking, statistics, validation, record equality, struct copies and the daily booking limit. No testing packages needed.

## Menu

| Choice | Operation |
|---|---|
| 1 | Register customer |
| 2 | Book domestic shipment |
| 3 | Book international shipment |
| 4 | Book express shipment |
| 5 | Display all shipments |
| 6 | Track shipment |
| 7 | Calculate delivery charge estimate |
| 8 | Calculate package dimensions |
| 9 | Update delivery status |
| 10 | Cancel shipment |
| 11 | Display shipment statistics |
| 12 | Exit |

## Pricing rules

- Domestic: Rs. 50/kg.
- International: Rs. 500/kg + customs charge.
- Express: domestic charge + Rs. 200.
- Optional insurance: flat Rs. 100 for International or Express (illustrative amount based on the assignment's sample).
- GST: illustrative 18% of delivery, customs and insurance combined.
- Distance and volumetric weight are displayed; actual booking charges use package weight and the shipment type, as specified.
- The overload demonstration uses an illustrative distance surcharge of Rs. 2/km. It is not used in actual shipment invoices.
- Customs are included exactly once in an international invoice.

## Sample customer data

Two example customers are automatically added when the program starts.

| ID | Name | Email | Phone | City |
|---|---|---|---|---|
| 1 | Ravi Kumar | ravi@example.com | 9876543210 | Vijayawada |
| 2 | Sai Kumar | sai@example.com | 9876543211 | Hyderabad |

## Sample express booking

Choose **4** and enter the following in order:

```text
Ravi Kumar
Sai Kumar
Vijayawada
Hyderabad
10
50
40
30
275
Telangana
High
24
y
```

Expected invoice (first booking receives shipment ID SH1001):

```text
Base Delivery Charge : Rs. 500.00
Express Charge       : Rs. 200.00
Insurance Charge     : Rs. 100.00
Subtotal             : Rs. 800.00
GST (18%)            : Rs. 144.00
Final Amount         : Rs. 944.00
Shipment Booked Successfully!
```

Next try 6 and enter SH1001 to track the shipment.
Choose 9, enter SH1001, select 2 (In Transit), and enter Guntur as current location.
Then track it again. You can select 4 (Delivered) in the status menu to complete delivery.

## Testing invalid inputs

| Test | Expected behavior |
|---|---|
| Weight: -10, 0 or 51 | InvalidWeightException and retry |
| Weight: abc | FormatException handled and retry |
| Weight: 1e999 | OverflowException handled and retry |
| Empty destination or same as source | InvalidDestinationException and retry |
| Unknown shipment ID | ShipmentNotFoundException and return to menu |
| Dimensions: negative or zero | Friendly validation and retry |
| 21st same-day booking | DeliveryLimitExceededException |
| Change delivered/cancelled status | Friendly error |
| `--demo` | Controlled examples of all seven built-in exceptions, custom exceptions, filter and finally |

## C# concepts and where to study them

| Concept | File(s) |
|---|---|
| Namespaces and using | All source files |
| Single-level inheritance | DomesticShipment.cs |
| Multilevel, hybrid inheritance | ExpressShipment.cs |
| Hierarchical, multiple interfaces | InternationalShipment.cs |
| virtual, override and base | Shipment.cs and derived shipment classes |
| Interface declarations | Interfaces/ |
| Interface references / loose coupling | DeliveryService.cs, Program.cs, ConceptDemo.cs |
| Early binding / overloads | ShipmentService.cs, ConceptDemo.cs |
| Late binding / overriding | Program.cs, ConceptDemo.cs |
| Positional records, equality and with | Customer.cs, TrackingDetails.cs, ConceptDemo.cs |
| Struct, value-type copy, interface | PackageDimensions.cs, ConceptDemo.cs |
| Named tuples and deconstruction | ShipmentService.cs, Program.cs, ConceptDemo.cs |
| dynamic, var and runtime binder handling | ConceptDemo.cs |
| Built-in and custom exceptions, when filter | InputHelper.cs, Program.cs, ConceptDemo.cs, Exceptions/ |
| Arrays and daily booking limit | ShipmentService.cs |
| Self-tests | ProjectTests.cs |

## Project structure

```text
CourierManagementSystem/
├── CourierManagementSystem.csproj
├── Program.cs
├── Models/
│   ├── Shipment.cs
│   ├── DomesticShipment.cs
│   ├── InternationalShipment.cs
│   ├── ExpressShipment.cs
│   ├── Customer.cs
│   ├── PackageDimensions.cs
│   └── TrackingDetails.cs
├── Interfaces/
│   ├── ITrackable.cs
│   ├── IInsurable.cs
│   ├── IDeliverable.cs
│   └── IMeasurable.cs
├── Services/
│   ├── ShipmentService.cs
│   └── DeliveryService.cs
├── Exceptions/
│   ├── InvalidWeightException.cs
│   ├── ShipmentNotFoundException.cs
│   ├── InvalidDestinationException.cs
│   └── DeliveryLimitExceededException.cs
└── Utilities/
    ├── InputHelper.cs
    ├── ConceptDemo.cs
    └── ProjectTests.cs
```

## Student-level implementation notes

- Data is stored only in memory in fixed arrays (100 customers and 1,000 shipments).
- Exiting the app clears all added customers and shipments; example customers are loaded again next time.
- The limit of 20 bookings applies per calendar day within the current running application. Cancelling a booking does not restore its daily slot.
- Delivery status and current location are entered manually; there is no live GPS or online tracking.
- Sender and receiver names are entered when booking; registering customers is an independent demonstration of records.
- Controlled exception examples intentionally trigger exceptions only in demo mode, not during normal operation.
- The source files and archive were reviewed in the creation workspace. The .NET SDK was unavailable there, so the application and included self-tests must be built/run on a machine with .NET 8 SDK.
