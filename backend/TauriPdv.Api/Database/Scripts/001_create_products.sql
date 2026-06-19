IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Sku NVARCHAR(32) NOT NULL,
        Name NVARCHAR(160) NOT NULL,
        Price DECIMAL(18, 2) NOT NULL,
        StockQuantity INT NOT NULL CONSTRAINT DF_Products_StockQuantity DEFAULT 0,
        IsActive BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT 1,
        CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_Products_CreatedAtUtc DEFAULT SYSUTCDATETIME()
    );

    CREATE UNIQUE INDEX UX_Products_Sku ON dbo.Products(Sku);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (Sku, Name, Price, StockQuantity)
    VALUES
        (N'PDV-CAFE-250', N'Cafe premium 250g', 18.90, 24),
        (N'PDV-ACUC-001', N'Acucar cristal 1kg', 5.49, 40),
        (N'PDV-LEIT-001', N'Leite integral 1L', 4.99, 32);
END;
GO
