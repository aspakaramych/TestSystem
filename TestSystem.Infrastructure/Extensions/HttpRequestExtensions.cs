using Microsoft.AspNetCore.Http;
using TestSystem.Core.Constants;

namespace TestSystem.Infrastructure.Extensions;

public static class HttpRequestExtensions
{
    public static Guid GetUserId(this HttpRequest request)
    {
        var userIdHeader = request.Headers[HeaderNames.UserId].ToString();
        Guid.TryParse(userIdHeader, out var userId);
        return userId;
    }
}
