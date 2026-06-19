using TauriPdv.Api.Database;
using TauriPdv.Api.Products;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("Connection string 'SqlServer' was not configured.");

builder.Services.AddSingleton(new SqlConnectionFactory(connectionString));
builder.Services.AddScoped<ProductRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyHeader().AllowAnyMethod().WithOrigins(origins);
            return;
        }

        policy.AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Configuration.GetValue("Database:RunMigrationsOnStartup", true))
{
    DatabaseMigrator.Migrate(connectionString, app.Logger);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "TauriPdv.Api",
    time = DateTimeOffset.UtcNow
}));

app.MapGet("/api/products", async (ProductRepository products, CancellationToken cancellationToken) =>
{
    var result = await products.GetAllAsync(cancellationToken);
    return Results.Ok(result);
});

app.MapGet("/api/products/{id:int}", async (int id, ProductRepository products, CancellationToken cancellationToken) =>
{
    var product = await products.GetByIdAsync(id, cancellationToken);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.Run();
