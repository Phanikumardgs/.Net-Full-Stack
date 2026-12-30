# HTTP Response and Custom Exception Handling System

A simple student-level C# console application for practicing HTTP status codes and exception handling. The application simulates requests locally; it never makes an actual HTTP request and does not require a database, external API, real credentials, or external NuGet packages.

## Requirements

- .NET 8 SDK (not only the runtime)
- VS Code / Visual Studio / terminal

## How to run

Extract the ZIP, open the extracted `HttpResponseHandler` folder, and open a terminal in that folder.

```powershell
dotnet --version
dotnet build
dotnet run
```

In Visual Studio, open `HttpResponseHandler.csproj` and press Ctrl+F5.

### Optional demonstration and tests

```powershell
dotnet run -- --demo
dotnet run -- --test
```

- `--demo` runs every supported status code through the normal request handler and displays totals.
- `--test` checks every supported code, concrete exception types, metadata, cache reuse, redirection methods, unsupported codes, statistics, and request history. It uses simple assertions rather than external testing packages.

## Main menu

1. Simulate Successful Response
2. Simulate Redirection Response
3. Simulate Client-Side Error
4. Simulate Server-Side Error
5. Enter Custom HTTP Status Code
6. Display Request History
7. Display Response Statistics
8. Exit

Options 1–4 display the available codes for their category. Enter one of those codes, or enter 0 to return to the menu. Option 5 accepts any integer; unsupported codes are handled without terminating the program.

## Supported HTTP status codes (24)

| Category | Codes |
|---|---|
| Successful | 200 OK, 201 Created, 202 Accepted, 204 No Content |
| Redirection | 301 Moved Permanently, 302 Found, 303 See Other, 304 Not Modified, 307 Temporary Redirect, 308 Permanent Redirect |
| Client-side errors | 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found, 405 Method Not Allowed, 408 Request Timeout, 409 Conflict, 422 Unprocessable Content, 429 Too Many Requests |
| Server-side errors | 500 Internal Server Error, 501 Not Implemented, 502 Bad Gateway, 503 Service Unavailable, 504 Gateway Timeout |

## Sample usage

### Successful response

Choose 1, then 200.

```text
HTTP RESPONSE
Request URL : /api/profile
HTTP Method : GET
Status Code : 200
Status Name : OK
Category    : Success
Message     : Request processed successfully.
Data        : User: Ravi Kumar, ID: 101
```

The record's ToString() output is also displayed. Every processed request prints completion, timestamp and total processed requests.

### Client-side error

Choose 3, then 403.

```text
CLIENT-SIDE ERROR
Request URL : /api/admin/dashboard
HTTP Method : GET
Status Code : 403
Status Name : Forbidden
Exception   : ForbiddenException
Message     : You do not have permission to access this resource.
```

### Redirect and cache

- Choose 2, then 301: original URL /api/v1/profile redirects to /api/v2/profile.
- Choose 2, then 303: POST redirects to GET.
- Choose 2, then 307: POST remains POST.
- Choose 2, then 308: PUT remains PUT.
- Choose 1 then 200, followed by 2 then 304: the previously cached profile data is reused. 304 does not throw an exception and is counted as a redirection-category response.

### Error filters

Choose client status 401 or 429, or server status 503 or 504. Each uses a specific filtered catch block and prints a suggestion.

### Request history and statistics

After choosing all 24 supported codes exactly once, select option 7.

```text
Total Requests       : 24
Successful Responses : 4
Redirection Responses: 6
Client-Side Errors   : 9
Server-Side Errors   : 5
```

A numeric unsupported code entered through option 5 is recorded separately as an unsupported attempt. Total Requests includes such attempts, but none of the four supported category counters increases.

## Exception hierarchy and project structure

```text
HttpResponseHandler/
├── HttpResponseHandler.csproj
├── Program.cs
├── Models/
│   ├── ApiResponse.cs
│   └── RequestHistory.cs
├── Services/
│   └── HttpResponseService.cs
├── Exceptions/
│   ├── HttpResponseException.cs
│   ├── RedirectionException.cs
│   ├── MovedPermanentlyException.cs
│   ├── FoundRedirectException.cs
│   ├── SeeOtherException.cs
│   ├── TemporaryRedirectException.cs
│   ├── PermanentRedirectException.cs
│   ├── ClientErrorException.cs
│   ├── BadRequestException.cs
│   ├── UnauthorizedException.cs
│   ├── ForbiddenException.cs
│   ├── NotFoundException.cs
│   ├── MethodNotAllowedException.cs
│   ├── RequestTimeoutException.cs
│   ├── ConflictException.cs
│   ├── UnprocessableContentException.cs
│   ├── TooManyRequestsException.cs
│   ├── ServerErrorException.cs
│   ├── InternalServerErrorException.cs
│   ├── NotImplementedException.cs
│   ├── BadGatewayException.cs
│   ├── ServiceUnavailableException.cs
│   └── GatewayTimeoutException.cs
└── Utilities/
    └── ProjectTests.cs
```

All concrete HTTP exceptions inherit one of the three category classes, which inherit HttpResponseException, which inherits Exception. Categories and concrete exceptions demonstrate hierarchical and multilevel inheritance and constructor chaining using base.

A custom NotImplementedException is intentionally defined for HTTP 501. A using alias in the service and tests distinguishes it from System.NotImplementedException.

## Concepts checklist

| Concept | Where to find it |
|---|---|
| Namespaces, classes, constructors, base | Models, Exceptions, Services |
| Multilevel and hierarchical inheritance | Exceptions |
| Custom HTTP exceptions | Each separate exception file |
| Successful response record / nullable object Data | ApiResponse.cs |
| HTTP status code switch | HandleResponse() |
| Authentication, authorization, validation, resource lookup | HttpResponseService.cs |
| Exception throw and rethrow (throw;) | HandleResponse(), ExecuteRequest() |
| Multiple catches, filters (when), finally | ProcessRequest() |
| Named tuple statistics | GetResponseStatistics() |
| Static variable | nextRequestId in HttpResponseService |
| Menu, history and statistics | Program.cs, HttpResponseService.cs |
| Tests for all codes | ProjectTests.cs |

## Implementation notes

- Requests and server failures are predefined simulations selected by status code. No network calls are made.
- 429 simulates a request-limit breach, not a real rate-limiting timer.
- 3xx responses normally do not indicate errors. This exercise throws custom redirect exceptions to demonstrate inheritance and exception handling.
- 304 has no new response body. The ApiResponse.Data displayed for 304 represents reused cached data, not a new HTTP body.
- The initial cache contains sample data, and 200 updates that cache.
- HTTP 307 and 308 preserve the original HTTP method; 303 in this exercise redirects POST to GET.
- History, counters and the cache live in memory and reset when the application exits.
- The .NET SDK was not present in the creation workspace. Source and archive structure were checked, but build and runtime tests must be run on a machine with .NET 8 SDK.
