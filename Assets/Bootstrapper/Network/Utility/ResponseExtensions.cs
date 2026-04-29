using Alec.Api;
using Alec.Core;

public static class ResponseExtensions
{
    public static bool IsSuccess(this IResponse resp)
        => resp != null && resp.Status == ResponseStatus.SUCCEED;

    public static bool IsRetryable(this IResponse resp)
    {
        if (resp == null) return true;

        switch (resp.Status)
        {
            case ResponseStatus.INTERNET_ERROR:
            case ResponseStatus.SERVER_ERROR:
            case ResponseStatus.HTTP_ERROR:
            case ResponseStatus.DataProcessingError:
                return true;

            case ResponseStatus.NOT_AUTHENTICATED:
                return false; // should trigger re-auth instead

            default:
                return false;
        }
    }

    public static string Describe(this IResponse resp)
    {
        if (resp == null) return "Null response";
        return $"Status: {resp.Status} | Code: {resp.Code} | Message: {resp.Message} | Error: {resp.Error}";
    }
}
