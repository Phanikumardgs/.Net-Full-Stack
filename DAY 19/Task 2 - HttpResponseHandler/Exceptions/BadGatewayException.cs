namespace HttpResponseHandler.Exceptions;

public class BadGatewayException : ServerErrorException
{
    public BadGatewayException(string requestUrl)
        : base(502, "Bad Gateway", requestUrl, "The upstream service returned an invalid response.")
    {
    }
}
