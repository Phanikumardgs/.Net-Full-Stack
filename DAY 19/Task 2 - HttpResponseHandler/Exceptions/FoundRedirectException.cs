namespace HttpResponseHandler.Exceptions;

public class FoundRedirectException : RedirectionException
{
    public FoundRedirectException(string requestUrl, string redirectUrl, string requestMethod = "GET")
        : base(302, "Found", requestUrl, redirectUrl,
            "The resource is temporarily available at a new location.", requestMethod, requestMethod)
    {
    }
}
