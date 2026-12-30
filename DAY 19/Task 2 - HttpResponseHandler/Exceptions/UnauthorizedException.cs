namespace HttpResponseHandler.Exceptions;

public class UnauthorizedException : ClientErrorException
{
    public UnauthorizedException(string requestUrl)
        : base(401, "Unauthorized", requestUrl, "An authentication token is missing or invalid.")
    {
    }
}
