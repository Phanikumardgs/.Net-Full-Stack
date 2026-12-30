namespace HttpResponseHandler.Exceptions;

public class MovedPermanentlyException : RedirectionException
{
    public MovedPermanentlyException(string requestUrl, string redirectUrl, string requestMethod = "GET")
        : base(301, "Moved Permanently", requestUrl, redirectUrl,
            "The requested resource has moved permanently.", requestMethod, requestMethod)
    {
    }
}
