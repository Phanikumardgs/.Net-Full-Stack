using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;
using ApiNotImplementedException = HttpResponseHandler.Exceptions.NotImplementedException;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    // Static variable: request IDs are shared across service objects.
    private static int nextRequestId = 1;

    private readonly List<RequestHistory> history = new();
    private int totalRequests;
    private int successfulResponses;
    private int redirectionResponses;
    private int clientSideErrors;
    private int serverSideErrors;

    private string requestUrl = "/api/profile";
    private string requestMethod = "GET";

    // Pretend that a previous request saved this profile in a local cache.
    private ApiResponse cachedProfile = new(200, "OK", "Cached profile.",
        "User: Ravi Kumar, ID: 101", DateTime.Now);

    public void ProcessRequest(int statusCode)
    {
        int requestId = nextRequestId++;
        totalRequests++;

        try
        {
            ApiResponse response = ExecuteRequest(statusCode, requestId);
            DisplayResponse(response);
        }
        // Specific catches and exception filters must be before parent classes.
        catch (UnauthorizedException ex) when (ex.StatusCode == 401)
        {
            DisplayError(ex);
            Console.WriteLine("Suggestion: provide a valid simulated authentication token.");
        }
        catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
        {
            DisplayError(ex);
            Console.WriteLine("Suggestion: wait before sending more requests.");
        }
        catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
        {
            DisplayError(ex);
            Console.WriteLine("Suggestion: retry later when the service is available.");
        }
        catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
        {
            DisplayError(ex);
            Console.WriteLine("Suggestion: retry after the upstream service responds.");
        }
        catch (NotFoundException ex)
        {
            DisplayError(ex);
            Console.WriteLine("Suggestion: check the resource ID.");
        }
        catch (RedirectionException ex) { DisplayError(ex); }
        catch (ClientErrorException ex) { DisplayError(ex); }
        catch (ServerErrorException ex) { DisplayError(ex); }
        catch (HttpResponseException ex) { DisplayError(ex); }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Unsupported HTTP status code: {ex.ActualValue}");
            Console.WriteLine("Select a supported status code and try again.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nRequest execution completed.");
            Console.WriteLine($"Request execution timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Total number of processed requests: {totalRequests}");
        }
    }

    private ApiResponse ExecuteRequest(int statusCode, int requestId)
    {
        try
        {
            ApiResponse response = HandleResponse(statusCode);
            SaveHistory(requestId, response.StatusCode, response.StatusName,
                response.Message, response.Timestamp);
            return response;
        }
        catch (HttpResponseException ex)
        {
            SaveHistory(requestId, ex.StatusCode, ex.StatusName, ex.Message, ex.Timestamp);

            // Rethrow the same exception while preserving its original stack trace.
            // ProcessRequest catches it using the appropriate exception type.
            throw;
        }
        catch (ArgumentOutOfRangeException)
        {
            SaveHistory(requestId, statusCode, "Unsupported", "Unsupported status code.", DateTime.Now);
            throw;
        }
    }

    public ApiResponse HandleResponse(int statusCode)
    {
        // Set the URL and HTTP method for the selected simulated scenario.
        SetRequestDetails(statusCode);

        switch (statusCode)
        {
            case 200:
                cachedProfile = CreateResponse(200, "OK", "Request processed successfully.",
                    "User: Ravi Kumar, ID: 101");
                return cachedProfile;
            case 201:
                return CreateResponse(201, "Created", "New resource created successfully.",
                    "User ID: 102");
            case 202:
                return CreateResponse(202, "Accepted", "Request accepted for background processing.",
                    "Job ID: JOB101");
            case 204:
                return CreateResponse(204, "No Content", "Resource deleted successfully.", null);

            case 301:
            case 302:
            case 303:
            case 307:
            case 308:
                RedirectRequest(statusCode);
                break;
            case 304:
                // No new response body: the previously stored representation is reused.
                return CreateResponse(304, "Not Modified",
                    "Resource has not changed. Reusing cached response.", cachedProfile.Data);

            case 400:
                ValidateRequest(false);
                break;
            case 401:
                AuthenticateUser(false);
                break;
            case 403:
                AuthorizeUser(false);
                break;
            case 404:
                FindResource(false);
                break;
            case 405: // Unsupported PATCH on a read-only resource.
                throw new MethodNotAllowedException(requestUrl);
            case 408: // Simulated request did not arrive before timeout.
                throw new RequestTimeoutException(requestUrl);
            case 409: // Predefined condition: the submitted email already exists.
                throw new ConflictException(requestUrl);
            case 422: // Valid JSON-like format, but invalid field values.
                throw new UnprocessableContentException(requestUrl);
            case 429: // Simulated 6 attempts with a limit of 5.
                throw new TooManyRequestsException(requestUrl);

            case 500: // Predefined database failure (no real database).
                throw new InternalServerErrorException(requestUrl);
            case 501: // Feature is not implemented on the simulated server.
                throw new ApiNotImplementedException(requestUrl);
            case 502: // Invalid upstream response.
                throw new BadGatewayException(requestUrl);
            case 503: // Simulated maintenance.
                throw new ServiceUnavailableException(requestUrl);
            case 504: // Simulated upstream timeout.
                throw new GatewayTimeoutException(requestUrl);
            default:
                throw new ArgumentOutOfRangeException(nameof(statusCode), statusCode,
                    "HTTP status code is not supported by this application.");
        }

        // Only reached if a predefined failing condition is accidentally changed.
        throw new InvalidOperationException("The selected failure scenario did not throw an exception.");
    }

    public void ValidateRequest(bool validData)
    {
        if (!validData)
            throw new BadRequestException(requestUrl);
    }

    public void AuthenticateUser(bool hasValidToken)
    {
        // Boolean only: never request or use real credentials.
        if (!hasValidToken)
            throw new UnauthorizedException(requestUrl);
    }

    public void AuthorizeUser(bool hasPermission)
    {
        if (!hasPermission)
            throw new ForbiddenException(requestUrl);
    }

    public void FindResource(bool exists)
    {
        if (!exists)
            throw new NotFoundException(requestUrl);
    }

    public void RedirectRequest(int statusCode)
    {
        // The exercise deliberately throws 3xx exceptions instead of following URLs.
        switch (statusCode)
        {
            case 301:
                throw new MovedPermanentlyException(requestUrl, "/api/v2/profile", requestMethod);
            case 302:
                throw new FoundRedirectException(requestUrl, "/api/temporary/profile", requestMethod);
            case 303:
                throw new SeeOtherException(requestUrl, "/api/orders/101", requestMethod);
            case 307:
                throw new TemporaryRedirectException(requestUrl, "/api/temporary/upload", requestMethod);
            case 308:
                throw new PermanentRedirectException(requestUrl, "/api/v2/settings", requestMethod);
            default:
                throw new ArgumentOutOfRangeException(nameof(statusCode), statusCode, "Not a supported redirect.");
        }
    }

    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine(response.StatusCode == 304 ? "REDIRECTION RESPONSE" : "HTTP RESPONSE");
        Console.WriteLine($"Request URL : {requestUrl}");
        Console.WriteLine($"HTTP Method : {requestMethod}");
        Console.WriteLine($"Status Code : {response.StatusCode}");
        Console.WriteLine($"Status Name : {response.StatusName}");
        Console.WriteLine($"Category    : {GetCategory(response.StatusCode)}");
        Console.WriteLine($"Message     : {response.Message}");
        string dataLabel = response.StatusCode == 304 ? "Cached Data" : "Data";
        Console.WriteLine($"{dataLabel,-12}: {response.Data ?? "(No content)"}");
        Console.WriteLine($"Timestamp   : {response.Timestamp:g}");
        Console.WriteLine($"Response Record: {response.ToString()}");
    }

    private void DisplayError(HttpResponseException ex)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine(ex is RedirectionException ? "REDIRECTION RESPONSE" : GetCategory(ex.StatusCode).ToUpperInvariant());
        Console.WriteLine($"Request URL : {ex.RequestUrl}");
        Console.WriteLine($"HTTP Method : {requestMethod}");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Exception   : {ex.GetType().Name}");
        Console.WriteLine($"Message     : {ex.Message}");
        if (ex is RedirectionException redirect)
        {
            Console.WriteLine($"Redirect URL: {redirect.RedirectUrl}");
            Console.WriteLine($"Original HTTP Method  : {redirect.RequestMethod}");
            Console.WriteLine($"Redirected HTTP Method: {redirect.RedirectMethod}");
            if (ex.StatusCode == 307 || ex.StatusCode == 308)
                Console.WriteLine("HTTP method preserved: " + (redirect.RequestMethod == redirect.RedirectMethod));
        }
        Console.WriteLine($"Timestamp   : {ex.Timestamp:g}");
    }

    private static ApiResponse CreateResponse(int code, string name, string message, object? data)
        => new(code, name, message, data, DateTime.Now);

    private void SetRequestDetails(int statusCode)
    {
        (requestUrl, requestMethod) = statusCode switch
        {
            200 or 304 => ("/api/profile", "GET"),
            201 => ("/api/users", "POST"),
            202 => ("/api/reports/generate", "POST"),
            204 => ("/api/users/101", "DELETE"),
            301 => ("/api/v1/profile", "GET"),
            302 => ("/api/profile", "GET"),
            303 => ("/api/orders", "POST"),
            307 => ("/api/upload", "POST"),
            308 => ("/api/v1/settings", "PUT"),
            400 => ("/api/users", "POST"),
            401 => ("/api/login", "POST"),
            403 => ("/api/admin/dashboard", "GET"),
            404 => ("/api/users/999", "GET"),
            405 => ("/api/profile", "PATCH"),
            408 => ("/api/profile", "GET"),
            409 or 422 => ("/api/register", "POST"),
            429 => ("/api/search", "GET"),
            500 => ("/api/users", "POST"),
            501 => ("/api/export", "GET"),
            502 or 504 => ("/api/payment/status", "GET"),
            503 => ("/api/reports", "GET"),
            _ => ("/api/custom", "GET")
        };
    }

    private static string GetCategory(int code) => code switch
    {
        200 or 201 or 202 or 204 => "Success",
        301 or 302 or 303 or 304 or 307 or 308 => "Redirection",
        400 or 401 or 403 or 404 or 405 or 408 or 409 or 422 or 429 => "Client-Side Error",
        500 or 501 or 502 or 503 or 504 => "Server-Side Error",
        _ => "Unsupported"
    };

    private void SaveHistory(int requestId, int code, string name, string message, DateTime timestamp)
    {
        string category = GetCategory(code);
        switch (category)
        {
            case "Success": successfulResponses++; break;
            case "Redirection": redirectionResponses++; break;
            case "Client-Side Error": clientSideErrors++; break;
            case "Server-Side Error": serverSideErrors++; break;
        }
        history.Add(new RequestHistory(requestId, requestUrl, requestMethod, code, name,
            category, message, timestamp));
    }

    public void DisplayRequestHistory()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("REQUEST HISTORY");
        if (history.Count == 0)
            Console.WriteLine("No requests processed yet.");

        foreach (RequestHistory item in history)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Request #{item.RequestNumber} | {item.Timestamp:g}");
            Console.WriteLine($"{item.Method} {item.RequestUrl}");
            Console.WriteLine($"{item.StatusCode} {item.StatusName} ({item.Category})");
            Console.WriteLine(item.Message);
        }
    }

    public (int TotalRequests, int SuccessfulResponses, int RedirectionResponses,
        int ClientSideErrors, int ServerSideErrors) GetResponseStatistics()
    {
        return (totalRequests, successfulResponses, redirectionResponses, clientSideErrors, serverSideErrors);
    }
}
