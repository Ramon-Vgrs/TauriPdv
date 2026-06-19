namespace TauriPdv.Api.Products;

public sealed record Product(
    int Id,
    string Sku,
    string Name,
    decimal Price,
    int StockQuantity,
    bool IsActive);
