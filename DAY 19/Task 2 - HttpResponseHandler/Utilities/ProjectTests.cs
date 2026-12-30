using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;
using HttpResponseHandler.Services;
using ApiNotImplementedException = HttpResponseHandler.Exceptions.NotImplementedException;

namespace HttpResponseHandler.Utilities;

// Simple checks with no external unit-testing package.
public static class ProjectTests
{
    private static int passed;
    private static int failed;

    public static int Run()
    {
        HttpResponseService service = new();

        ApiResponse? firstProfile = null;
        (int Code, string Name)[] responses =
        {
            (200, "OK"), (201, "Created"), (202, "Accepted"),
            (204, "No Content"), (304, "Not Modified")
        };

        foreach (var item in responses)
        {
            Check($"HTTP {item.Code} {item.Name}", () =>
            {
                ApiResponse response = service.HandleResponse(item.Code);
                if (response.StatusCode != item.Code || response.StatusName != item.Name
                    || response.Timestamp == default || string.IsNullOrWhiteSpace(response.Message))
                    return false;

                if (item.Code == 200)
                    firstProfile = response;

                if (item.Code == 304)
                    return firstProfile != null && object.ReferenceEquals(response.Data, firstProfile.Data)
                        && response.Message.Contains("cached");

                return item.Code == 204 ? response.Data == null : response.Data != null;
            });
        }

        (int Code, string Name, Type ExceptionType)[] errors =
        {
            (301, "Moved Permanently", typeof(MovedPermanentlyException)),
            (302, "Found", typeof(FoundRedirectException)),
            (303, "See Other", typeof(SeeOtherException)),
            (307, "Temporary Redirect", typeof(TemporaryRedirectException)),
            (308, "Permanent Redirect", typeof(PermanentRedirectException)),
            (400, "Bad Request", typeof(BadRequestException)),
            (401, "Unauthorized", typeof(UnauthorizedException)),
            (403, "Forbidden", typeof(ForbiddenException)),
            (404, "Not Found", typeof(NotFoundException)),
            (405, "Method Not Allowed", typeof(MethodNotAllowedException)),
            (408, "Request Timeout", typeof(RequestTimeoutException)),
            (409, "Conflict", typeof(ConflictException)),
            (422, "Unprocessable Content", typeof(UnprocessableContentException)),
            (429, "Too Many Requests", typeof(TooManyRequestsException)),
            (500, "Internal Server Error", typeof(InternalServerErrorException)),
            (501, "Not Implemented", typeof(ApiNotImplementedException)),
            (502, "Bad Gateway", typeof(BadGatewayException)),
            (503, "Service Unavailable", typeof(ServiceUnavailableException)),
            (504, "Gateway Timeout", typeof(GatewayTimeoutException))
        };

        foreach (var item in errors)
        {
            Check($"HTTP {item.Code} {item.Name}", () =>
            {
                try
                {
                    service.HandleResponse(item.Code);
                    return false; // Expected an exception.
                }
                catch (HttpResponseException ex)
                {
                    if (ex.GetType() != item.ExceptionType || ex.StatusCode != item.Code
                        || ex.StatusName != item.Name || string.IsNullOrEmpty(ex.RequestUrl)
                        || string.IsNullOrEmpty(ex.Message) || ex.Timestamp == default)
                        return false;

                    if (ex is RedirectionException redirect)
                    {
                        if (string.IsNullOrEmpty(redirect.RedirectUrl) ||
                            redirect.RedirectUrl == redirect.RequestUrl)
                            return false;
                        if (item.Code == 307 || item.Code == 308)
                            return redirect.RequestMethod == redirect.RedirectMethod
                                && redirect.RequestMethod != "GET";
                        if (item.Code == 303)
                            return redirect.RequestMethod == "POST" && redirect.RedirectMethod == "GET";
                        return true;
                    }
                    return item.Code < 500 ? ex is ClientErrorException : ex is ServerErrorException;
                }
            });
        }

        Check("Unsupported code throws ArgumentOutOfRangeException", () =>
        {
            try { service.HandleResponse(418); }
            catch (ArgumentOutOfRangeException) { return true; }
            return false;
        });

        Check("Successful validation methods do not throw", () =>
        {
            service.ValidateRequest(true);
            service.AuthenticateUser(true);
            service.AuthorizeUser(true);
            service.FindResource(true);
            return true;
        });

        // Run every code through actual request catch blocks, then check statistics.
        string output;
        TextWriter originalOutput = Console.Out;
        using (StringWriter capture = new())
        {
            try
            {
                Console.SetOut(capture);
                foreach (var item in responses)
                    service.ProcessRequest(item.Code);
                foreach (var item in errors)
                    service.ProcessRequest(item.Code);
                service.ProcessRequest(418);
                service.DisplayRequestHistory();
                output = capture.ToString();
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        Check("Statistics: 4 successful, 6 redirects, 9 client errors, 5 server errors, 1 unsupported",
            () => service.GetResponseStatistics() == (25, 4, 6, 9, 5));
        Check("Finally executed for every request", () =>
            output.Split("Request execution completed.").Length - 1 == 25
            && output.Contains("Total number of processed requests: 25"));
        Check("Exception filters handled", () => output.Contains("provide a valid simulated authentication token")
            && output.Contains("wait before sending more requests")
            && output.Contains("retry later when the service is available")
            && output.Contains("retry after the upstream service responds"));
        Check("History includes every request", () => output.Contains("REQUEST HISTORY")
            && output.Contains("Request #1 |")
            && output.Contains("Request #25 |")
            && output.Contains("418 Unsupported (Unsupported)"));
        Check("307 and 308 preserve HTTP methods", () => output.Contains("HTTP method preserved: True"));
        Check("204 and 304 are non-exception responses", () =>
            output.Contains("Data        : (No content)") && output.Contains("Cached Data"));

        Console.WriteLine($"\nTests: {passed} passed, {failed} failed.");
        return failed == 0 ? 0 : 1;
    }

    private static void Check(string name, Func<bool> test)
    {
        try
        {
            if (!test())
                throw new Exception("Unexpected result.");
            passed++;
            Console.WriteLine($"PASS: {name}");
        }
        catch (Exception ex)
        {
            failed++;
            Console.WriteLine($"FAIL: {name} - {ex.Message}");
        }
    }
}
