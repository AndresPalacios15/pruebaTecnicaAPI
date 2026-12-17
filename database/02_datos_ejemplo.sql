SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE Armeria;
GO

INSERT INTO dbo.Clase (Nombre, Descripcion)
SELECT v.Nombre, v.Descripcion
FROM (VALUES
    (1, N'Guerrero', N'Combatiente cuerpo a cuerpo'),
    (2, N'Arquero',  N'Ataca a distancia con arco y flechas'),
    (3, N'Chamán',   N'Invoca el poder de los espíritus'),
    (4, N'Mago',     N'Domina la magia arcana')
) AS v (Orden, Nombre, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Clase c WHERE c.Nombre = v.Nombre)
ORDER BY v.Orden;
GO

INSERT INTO dbo.Arma (Nombre, Descripcion, RarezaId, Precio)
SELECT v.Nombre, v.Descripcion, r.Id, v.Precio
FROM (VALUES
    (1, N'Daga oxidada',    N'Vieja, pero todavía corta', N'Común',      15.00),
    (2, N'Arco largo',      N'Gran alcance y precisión',  N'Rara',       250.00),
    (3, N'Bastón de fuego', N'Lanza bolas de fuego',      N'Épica',      1200.00),
    (4, N'Excalibur',       N'La espada legendaria',      N'Legendaria', 9999.99)
) AS v (Orden, Nombre, Descripcion, Rareza, Precio)
JOIN dbo.Rareza r ON r.Nombre = v.Rareza
WHERE NOT EXISTS (SELECT 1 FROM dbo.Arma a WHERE a.Nombre = v.Nombre AND a.Activa = 1)
ORDER BY v.Orden;
GO

INSERT INTO dbo.ArmaClase (ArmaId, ClaseId)
SELECT a.Id, c.Id
FROM (VALUES
    (N'Daga oxidada',    N'Guerrero'),
    (N'Daga oxidada',    N'Arquero'),
    (N'Daga oxidada',    N'Chamán'),
    (N'Daga oxidada',    N'Mago'),
    (N'Arco largo',      N'Arquero'),
    (N'Bastón de fuego', N'Chamán'),
    (N'Bastón de fuego', N'Mago'),
    (N'Excalibur',       N'Guerrero')
) AS v (Arma, Clase)
JOIN dbo.Arma  a ON a.Nombre = v.Arma AND a.Activa = 1
JOIN dbo.Clase c ON c.Nombre = v.Clase
WHERE NOT EXISTS (SELECT 1 FROM dbo.ArmaClase ac WHERE ac.ArmaId = a.Id AND ac.ClaseId = c.Id);
GO

SELECT a.Id, a.Nombre AS Arma, r.Nombre AS Rareza, a.Precio,
       STRING_AGG(c.Nombre, N', ') WITHIN GROUP (ORDER BY c.Id) AS Clases
FROM dbo.Arma a
JOIN dbo.Rareza r          ON r.Id = a.RarezaId
LEFT JOIN dbo.ArmaClase ac ON ac.ArmaId = a.Id
LEFT JOIN dbo.Clase c      ON c.Id = ac.ClaseId
WHERE a.Activa = 1
GROUP BY a.Id, a.Nombre, r.Nombre, a.Precio
ORDER BY a.Id;
GO
