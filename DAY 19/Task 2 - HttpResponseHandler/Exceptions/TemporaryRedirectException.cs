namespace HttpResponseHandler.Exceptions;

public class TemporaryRedirectException : RedirectionException
{
    public TemporaryRedirectException(string requestUrl, string redirectUrl, string requestMethod = "GET")
        : base(307, "Temporary Redirect", requestUrl, redirectUrl,
            "The resource has moved temporarily; preserve the HTTP method.", requestMethod, requestMethod)
    {
    }
}
