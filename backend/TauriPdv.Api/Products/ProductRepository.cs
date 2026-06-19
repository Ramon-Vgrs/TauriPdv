using Microsoft.Data.SqlClient;
using TauriPdv.Api.Database;

namespace TauriPdv.Api.Products;

public sealed class ProductRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, Sku, Name, Price, StockQuantity, IsActive
            FROM dbo.Products
            WHERE IsActive = 1
            ORDER BY Name;
            """;

        await using var connection = connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var products = new List<Product>();
        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(Map(reader));
        }

        return products;
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, Sku, Name, Price, StockQuantity, IsActive
            FROM dbo.Products
            WHERE Id = @id;
            """;

        await using var connection = connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    private static Product Map(SqlDataReader reader)
    {
        return new Product(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetDecimal(3),
            reader.GetInt32(4),
            reader.GetBoolean(5));
    }
}
