
--create database DeepSeek1;
GO

use DeepSeek1;

CREATE TABLE Products
(
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    
    CreateAt DATETIME2 NOT NULL,
    UpdateAt DATETIME2 NULL,
    IsActive BIT NOT NULL,

    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    Category NVARCHAR(100) NOT NULL
);

/* ALTER TABLE Products
ALTER COLUMN Name NVARCHAR(100) NOT NULL;

ALTER TABLE Products
ALTER COLUMN Description NVARCHAR(100) NOT NULL;

ALTER TABLE Products
ALTER COLUMN Category NVARCHAR(100) NOT NULL;

ALTER TABLE Products
ALTER COLUMN Price DECIMAL(18,2) NOT NULL;

ALTER TABLE Products
ALTER COLUMN Stock INT NOT NULL;

ALTER TABLE Products
ALTER COLUMN CreateAt DATETIME2 NOT NULL;

ALTER TABLE Products
ALTER COLUMN UpdateAt DATETIME2 NULL;

ALTER TABLE Products
ALTER COLUMN IsActive BIT NOT NULL; */

/*INSERT INTO Products
(Id, CreateAt, UpdateAt, IsActive, Name, Description, Price, Stock, Category)
VALUES
(NEWID(), GETUTCDATE(), NULL, 1, 'Laptop Lenovo ThinkPad X1', 'Laptop empresarial de alto rendimiento', 1250.00, 10, 'Electronics'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Mouse Logitech MX Master 3', 'Mouse inalámbrico ergonómico premium', 99.99, 50, 'Electronics'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Teclado Mecánico Redragon K552', 'Teclado gaming retroiluminado compacto', 65.50, 35, 'Electronics'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Monitor LG 27 UltraHD', 'Monitor 4K IPS de 27 pulgadas', 399.99, 20, 'Electronics'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Silla Ergonómica OfficePro', 'Silla ajustable para oficina con soporte lumbar', 220.00, 15, 'Furniture'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Escritorio Minimalista MDF', 'Escritorio moderno de madera MDF resistente', 180.00, 12, 'Furniture'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Auriculares Sony WH-1000XM4', 'Cancelación de ruido activa premium', 299.99, 25, 'Audio'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Tablet Samsung Galaxy Tab S6 Lite', 'Tablet Android de 10.4 pulgadas con S-Pen', 349.90, 18, 'Electronics'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Smartphone Xiaomi Redmi Note 13', 'Teléfono gama media con excelente cámara', 199.99, 40, 'Mobile'),

(NEWID(), GETUTCDATE(), NULL, 1, 'Impresora HP LaserJet Pro', 'Impresora láser monocromática rápida', 160.00, 14, 'Office'); */

