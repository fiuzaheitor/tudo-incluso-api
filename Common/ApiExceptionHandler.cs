using Microsoft.AspNetCore.Diagnostics;
using TudoInclusoApi.DTOs.Responses;

namespace TudoInclusoApi.Common;

public class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ApiException apiException) return false;

        context.Response.StatusCode = apiException.StatusCode;
        await context.Response.WriteAsJsonAsync(new ErrorResponse(apiException.Message), cancellationToken);
        return true;
    }
}
