using Cadeira.Business.Exceptions;
using Cadeira.Business.Resources;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Cadeira.App.Middleware;

internal sealed class ApiResponseMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api/panel") || context.Request.Path.StartsWithSegments("/api/auth"))
            context.Response.Headers.CacheControl = "no-store";
        try
        {
            await next(context);
        }
        catch (RuleException error)
        {
            await Results.Problem(statusCode: error.Status, title: error.Message,
                extensions: new Dictionary<string, object?> { ["code"] = error.Code }).ExecuteAsync(context);
        }
        catch (ScheduleConflictException error)
        {
            await Results.Conflict(new { message = error.Message, affected = error.Affected }).ExecuteAsync(context);
        }
        catch (SqlException error) when (error.Number is 51001 or 1205)
        {
            await Results.Problem(statusCode: 409, title: ApiMessages.AgendaChanged).ExecuteAsync(context);
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            await Results.Problem(statusCode: 409, title: ApiMessages.DuplicateRecord).ExecuteAsync(context);
        }
    }
}
