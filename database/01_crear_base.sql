SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'Armeria') IS NULL
    CREATE DATABASE Armeria;
GO

USE Armeria;
GO

IF OBJECT_ID(N'dbo.Rareza', N'U') IS NULL
    CREATE TABLE dbo.Rareza
    (
        Id            INT            NOT NULL,
        Nombre        NVARCHAR(50)   NOT NULL,
        PrecioMinimo  DECIMAL(10, 2) NOT NULL,
        PrecioMaximo  DECIMAL(10, 2) NOT NULL,
        MaxClases     INT            NULL,
        CONSTRAINT PK_Rareza           PRIMARY KEY (Id),
        CONSTRAINT UQ_Rareza_Nombre    UNIQUE (Nombre),
        CONSTRAINT CK_Rareza_Rango     CHECK (PrecioMinimo <= PrecioMaximo),
        CONSTRAINT CK_Rareza_MaxClases CHECK (MaxClases IS NULL OR MaxClases >= 1)
    );
GO

IF OBJECT_ID(N'dbo.Clase', N'U') IS NULL
    CREATE TABLE dbo.Clase
    (
        Id           INT IDENTITY(1, 1) NOT NULL,
        Nombre       NVARCHAR(50)       NOT NULL,
        Descripcion  NVARCHAR(200)      NULL,
        CONSTRAINT PK_Clase        PRIMARY KEY (Id),
        CONSTRAINT UQ_Clase_Nombre UNIQUE (Nombre)
    );
GO

IF OBJECT_ID(N'dbo.Arma', N'U') IS NULL
    CREATE TABLE dbo.Arma
    (
        Id           INT IDENTITY(1, 1) NOT NULL,
        Nombre       NVARCHAR(50)       NOT NULL,
        Descripcion  NVARCHAR(200)      NULL,
        RarezaId     INT                NOT NULL,
        Precio       DECIMAL(10, 2)     NOT NULL,
        Activa       BIT                NOT NULL CONSTRAINT DF_Arma_Activa DEFAULT (1),
        CONSTRAINT PK_Arma         PRIMARY KEY (Id),
        CONSTRAINT FK_Arma_Rareza  FOREIGN KEY (RarezaId) REFERENCES dbo.Rareza (Id),
        CONSTRAINT CK_Arma_Precio  CHECK (Precio > 0)
    );
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Arma_Nombre_Activa' AND object_id = OBJECT_ID(N'dbo.Arma'))
    CREATE UNIQUE INDEX UX_Arma_Nombre_Activa ON dbo.Arma (Nombre) WHERE Activa = 1;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Arma_RarezaId' AND object_id = OBJECT_ID(N'dbo.Arma'))
    CREATE INDEX IX_Arma_RarezaId ON dbo.Arma (RarezaId);
GO

IF OBJECT_ID(N'dbo.ArmaClase', N'U') IS NULL
    CREATE TABLE dbo.ArmaClase
    (
        ArmaId   INT NOT NULL,
        ClaseId  INT NOT NULL,
        CONSTRAINT PK_ArmaClase       PRIMARY KEY (ArmaId, ClaseId),
        CONSTRAINT FK_ArmaClase_Arma  FOREIGN KEY (ArmaId)  REFERENCES dbo.Arma (Id) ON DELETE CASCADE,
        CONSTRAINT FK_ArmaClase_Clase FOREIGN KEY (ClaseId) REFERENCES dbo.Clase (Id)
    );
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ArmaClase_ClaseId' AND object_id = OBJECT_ID(N'dbo.ArmaClase'))
    CREATE INDEX IX_ArmaClase_ClaseId ON dbo.ArmaClase (ClaseId);
GO

MERGE dbo.Rareza AS destino
USING (VALUES
    (1, N'Común',      1.00,    100.00,   NULL),
    (2, N'Rara',       100.01,  500.00,   NULL),
    (3, N'Épica',      500.01,  2000.00,  NULL),
    (4, N'Legendaria', 2000.01, 10000.00, 1)
) AS origen (Id, Nombre, PrecioMinimo, PrecioMaximo, MaxClases)
ON destino.Id = origen.Id
WHEN MATCHED THEN
    UPDATE SET Nombre       = origen.Nombre,
               PrecioMinimo = origen.PrecioMinimo,
               PrecioMaximo = origen.PrecioMaximo,
               MaxClases    = origen.MaxClases
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Id, Nombre, PrecioMinimo, PrecioMaximo, MaxClases)
    VALUES (origen.Id, origen.Nombre, origen.PrecioMinimo, origen.PrecioMaximo, origen.MaxClases);
GO

SELECT Id, Nombre, PrecioMinimo, PrecioMaximo, MaxClases
FROM dbo.Rareza
ORDER BY Id;
GO
