CREATE DATABASE CasoEstudioJN;
GO

USE CasoEstudioJN;
GO

CREATE TABLE CasasSistema (
    IdCasa          BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DescripcionCasa VARCHAR(30)   NOT NULL,
    PrecioCasa      DECIMAL(10,2) NOT NULL,
    UsuarioAlquiler VARCHAR(30)   NULL,
    FechaAlquiler   DATETIME      NULL
);
GO

INSERT INTO CasasSistema (DescripcionCasa, PrecioCasa, UsuarioAlquiler, FechaAlquiler)
VALUES 
('Casa en San José',    190000, NULL, NULL),
('Casa en Alajuela',    145000, NULL, NULL),
('Casa en Cartago',     115000, NULL, NULL),
('Casa en Heredia',     122000, NULL, NULL),
('Casa en Guanacaste',  105000, NULL, NULL);
GO

CREATE PROCEDURE spConsultarCasas
AS
BEGIN
    SELECT 
        IdCasa,
        DescripcionCasa,
        PrecioCasa,
        UsuarioAlquiler,
        CASE WHEN UsuarioAlquiler IS NULL THEN 'Disponible' ELSE 'Reservada' END AS Estado,
        FechaAlquiler
    FROM CasasSistema
    WHERE PrecioCasa BETWEEN 115000 AND 180000
    ORDER BY CASE WHEN UsuarioAlquiler IS NULL THEN 0 ELSE 1 END
END
GO

CREATE PROCEDURE spConsultarCasasDisponibles
AS
BEGIN
    SELECT IdCasa, DescripcionCasa, PrecioCasa
    FROM CasasSistema
    WHERE UsuarioAlquiler IS NULL
END
GO

CREATE PROCEDURE spAlquilarCasa
    @IdCasa BIGINT,
    @UsuarioAlquiler VARCHAR(30),
    @FechaAlquiler DATETIME
AS
BEGIN
    UPDATE CasasSistema
    SET UsuarioAlquiler = @UsuarioAlquiler,
        FechaAlquiler = @FechaAlquiler
    WHERE IdCasa = @IdCasa
END
GO
