namespace Cadeira.Domain;

public sealed class Member : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public required string Email { get; init; }
    public required string PasswordHash { get; set; }
    public string Role { get; init; } = "Owner";
    public Guid? BarberId { get; init; }
}
