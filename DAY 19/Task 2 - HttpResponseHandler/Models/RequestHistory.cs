namespace HttpResponseHandler.Models;

public record RequestHistory(int RequestNumber, string RequestUrl,
    string Method, int StatusCode, string StatusName, string Category,
    string Message, DateTime Timestamp);
