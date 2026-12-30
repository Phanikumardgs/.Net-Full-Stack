namespace HttpResponseHandler.Exceptions;

public class RedirectionException : HttpResponseException
{
    public string RedirectUrl { get; }
    public string RequestMethod { get; }
    public string RedirectMethod { get; }

    public RedirectionException(int statusCode, string statusName, string requestUrl,
        string redirectUrl, string message, string requestMethod, string redirectMethod)
        : base(statusCode, statusName, requestUrl, message)
    {
        RedirectUrl = redirectUrl;
        RequestMethod = requestMethod;
        RedirectMethod = redirectMethod;
    }
}
