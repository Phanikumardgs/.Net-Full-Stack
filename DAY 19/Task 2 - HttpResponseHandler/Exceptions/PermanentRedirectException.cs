namespace HttpResponseHandler.Exceptions;

public class PermanentRedirectException : RedirectionException
{
    public PermanentRedirectException(string requestUrl, string redirectUrl, string requestMethod = "GET")
        : base(308, "Permanent Redirect", requestUrl, redirectUrl,
            "The resource has moved permanently; preserve the HTTP method.", requestMethod, requestMethod)
    {
    }
}
