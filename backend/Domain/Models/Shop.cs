namespace Cadeira.Domain;

public sealed class Shop
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Slug { get; init; }
    public required string Address { get; set; }
    public string TimeZone { get; set; } = "America/Sao_Paulo";
    public bool Published { get; set; }
    public bool Paused { get; set; }
    public DateTime TrialEndsUtc { get; init; }
}
