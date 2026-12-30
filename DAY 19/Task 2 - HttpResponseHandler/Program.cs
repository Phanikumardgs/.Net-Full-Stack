using HttpResponseHandler.Services;
using HttpResponseHandler.Utilities;

namespace HttpResponseHandler;

public class Program
{
    private static readonly HttpResponseService service = new();

    // Each category lists the supported HTTP status codes and names.
    private static readonly (int Code, string Name)[] successCodes =
    {
        (200, "OK"), (201, "Created"), (202, "Accepted"), (204, "No Content")
    };

    private static readonly (int Code, string Name)[] redirectCodes =
    {
        (301, "Moved Permanently"), (302, "Found"), (303, "See Other"),
        (304, "Not Modified"), (307, "Temporary Redirect"), (308, "Permanent Redirect")
    };

    private static readonly (int Code, string Name)[] clientCodes =
    {
        (400, "Bad Request"), (401, "Unauthorized"), (403, "Forbidden"),
        (404, "Not Found"), (405, "Method Not Allowed"), (408, "Request Timeout"),
        (409, "Conflict"), (422, "Unprocessable Content"), (429, "Too Many Requests")
    };

    private static readonly (int Code, string Name)[] serverCodes =
    {
        (500, "Internal Server Error"), (501, "Not Implemented"), (502, "Bad Gateway"),
        (503, "Service Unavailable"), (504, "Gateway Timeout")
    };

    public static int Main(string[] args)
    {
        if (args.Length > 0)
        {
            if (args[0] == "--test")
                return ProjectTests.Run();

            if (args[0] == "--demo")
            {
                foreach (var item in successCodes.Concat(redirectCodes).Concat(clientCodes).Concat(serverCodes))
                    service.ProcessRequest(item.Code);
                DisplayStatistics();
                return 0;
            }

            Console.WriteLine("Use dotnet run, dotnet run -- --demo, or dotnet run -- --test.");
            return 1;
        }

        while (true)
        {
            ShowMenu();
            int? choice = ReadNumber("Enter your choice: ");
            if (choice == null)
                return 0; // End of input.

            switch (choice.Value)
            {
                case 1: SimulateCategory("SUCCESSFUL RESPONSES", successCodes); break;
                case 2: SimulateCategory("REDIRECTION RESPONSES", redirectCodes); break;
                case 3: SimulateCategory("CLIENT-SIDE ERRORS", clientCodes); break;
                case 4: SimulateCategory("SERVER-SIDE ERRORS", serverCodes); break;
                case 5:
                    int? customCode = ReadNumber("Enter HTTP Status Code: ");
                    if (customCode != null)
                        service.ProcessRequest(customCode.Value);
                    break;
                case 6: service.DisplayRequestHistory(); break;
                case 7: DisplayStatistics(); break;
                case 8:
                    Console.WriteLine("Thank you for using the HTTP Response Handling System!");
                    return 0;
                default:
                    Console.WriteLine("Invalid menu choice. Enter a number from 1 to 8.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("       HTTP RESPONSE HANDLING SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine("1. Simulate Successful Response");
        Console.WriteLine("2. Simulate Redirection Response");
        Console.WriteLine("3. Simulate Client-Side Error");
        Console.WriteLine("4. Simulate Server-Side Error");
        Console.WriteLine("5. Enter Custom HTTP Status Code");
        Console.WriteLine("6. Display Request History");
        Console.WriteLine("7. Display Response Statistics");
        Console.WriteLine("8. Exit");
    }

    private static void SimulateCategory(string title, (int Code, string Name)[] codes)
    {
        Console.WriteLine($"\n{title}");
        foreach (var item in codes)
            Console.WriteLine($"{item.Code} - {item.Name}");

        while (true)
        {
            int? statusCode = ReadNumber("Enter HTTP Status Code (0 to return): ");
            if (statusCode == null || statusCode == 0)
                return;

            if (Array.Exists(codes, item => item.Code == statusCode.Value))
            {
                service.ProcessRequest(statusCode.Value);
                return;
            }

            Console.WriteLine("Select one of the listed status codes.");
        }
    }

    private static int? ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                return null;
            if (int.TryParse(input.Trim(), out int value))
                return value;
            Console.WriteLine("Invalid input. Please enter a whole number.");
        }
    }

    private static void DisplayStatistics()
    {
        var stats = service.GetResponseStatistics();
        Console.WriteLine("\n========================================");
        Console.WriteLine("RESPONSE STATISTICS");
        Console.WriteLine($"Total Requests       : {stats.TotalRequests}");
        Console.WriteLine($"Successful Responses : {stats.SuccessfulResponses}");
        Console.WriteLine($"Redirection Responses: {stats.RedirectionResponses}");
        Console.WriteLine($"Client-Side Errors   : {stats.ClientSideErrors}");
        Console.WriteLine($"Server-Side Errors   : {stats.ServerSideErrors}");

        int unsupported = stats.TotalRequests - stats.SuccessfulResponses - stats.RedirectionResponses
            - stats.ClientSideErrors - stats.ServerSideErrors;
        if (unsupported > 0)
            Console.WriteLine($"Unsupported Attempts : {unsupported}");
    }
}
