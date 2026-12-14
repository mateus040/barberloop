namespace Cadeira.Business.ViewModels.Team;

public sealed record CreateMemberViewModel(string Email, string Password, string Role, Guid? BarberId);
