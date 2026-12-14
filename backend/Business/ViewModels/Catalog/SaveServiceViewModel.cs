namespace Cadeira.Business.ViewModels.Catalog;

public sealed record SaveServiceViewModel(
    string Name,
    int Minutes,
    decimal Price,
    int BufferMinutes,
    bool Public = true);
