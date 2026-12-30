namespace HttpResponseHandler.Exceptions;

public class SeeOtherException : RedirectionException
{
    public SeeOtherException(string requestUrl, string redirectUrl, string requestMethod = "GET")
        : base(303, "See Other", requestUrl, redirectUrl,
            "Retrieve the response from another resource using GET.", requestMethod, "GET")
    {
    }
}
