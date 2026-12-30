namespace HttpResponseHandler.Exceptions;

public class TooManyRequestsException : ClientErrorException
{
    public TooManyRequestsException(string requestUrl)
        : base(429, "Too Many Requests", requestUrl, "The simulated request limit has been exceeded.")
    {
    }
}
