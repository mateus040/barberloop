using Cadeira.Business.Resources;

namespace Cadeira.Business.Exceptions;

public sealed class RuleException(string code, string message, int status = 400) : Exception(message)
{
    public string Code { get; } = code;
    public int Status { get; } = status;

    public static RuleException NotFound() => new("not_found", ApiMessages.NotFound, 404);
    public static RuleException Forbidden() => new("forbidden", ApiMessages.Forbidden, 403);
    public static RuleException Conflict(string message) => new("conflict", message, 409);
}
