namespace Cadeira.Business.ViewModels.Auth;

public sealed record RegisterViewModel(
    string Name,
    string Slug,
    string Address,
    string Email,
    string Password);
