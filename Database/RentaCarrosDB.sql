-- ============================================================================
-- Base de Datos: RentaCarrosDB
-- Motor: Microsoft SQL Server (SSMS / LocalDB / SQL Server Express)
-- Descripción: Script idempotente de creación de tablas, restricciones,
--              procedimientos almacenados y usuario inicial.
--              Conserva los datos existentes al volver a ejecutarse.
-- ============================================================================

IF DB_ID(N'RentaCarrosDB') IS NULL
BEGIN
    CREATE DATABASE RentaCarrosDB;
END
GO

USE RentaCarrosDB;
GO

-- ============================================================================
-- 1. TABLAS
-- ============================================================================

IF OBJECT_ID(N'dbo.USUARIOS', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.USUARIOS (
        IdUsuario     INT IDENTITY(1,1) NOT NULL,
        NombreUsuario VARCHAR(50)       NOT NULL,
        Clave         VARCHAR(100)      NOT NULL,
        Rol           VARCHAR(30)       NOT NULL CONSTRAINT DF_USUARIOS_Rol DEFAULT ('Administrador'),
        Activo        BIT               NOT NULL CONSTRAINT DF_USUARIOS_Activo DEFAULT (1),
        CONSTRAINT PK_USUARIOS PRIMARY KEY CLUSTERED (IdUsuario),
        CONSTRAINT UQ_USUARIOS_NombreUsuario UNIQUE (NombreUsuario)
    );
END
GO

IF OBJECT_ID(N'dbo.CLIENTES', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CLIENTES (
        IdCliente  INT IDENTITY(1,1) NOT NULL,
        DUI        VARCHAR(10)       NOT NULL,
        Nombres    VARCHAR(60)       NOT NULL,
        Apellidos  VARCHAR(60)       NOT NULL,
        Telefono   VARCHAR(15)       NOT NULL,
        Licencia   VARCHAR(20)       NOT NULL,
        CONSTRAINT PK_CLIENTES PRIMARY KEY CLUSTERED (IdCliente),
        CONSTRAINT UQ_CLIENTES_DUI UNIQUE (DUI),
        CONSTRAINT UQ_CLIENTES_Licencia UNIQUE (Licencia)
    );
END
GO

IF OBJECT_ID(N'dbo.VEHICULOS', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VEHICULOS (
        IdVehiculo INT IDENTITY(1,1) NOT NULL,
        Placa      VARCHAR(15)       NOT NULL,
        Marca      VARCHAR(50)       NOT NULL,
        Modelo     VARCHAR(50)       NOT NULL,
        Anio       INT               NOT NULL,
        PrecioDia  DECIMAL(10, 2)    NOT NULL,
        Estado     VARCHAR(20)       NOT NULL CONSTRAINT DF_VEHICULOS_Estado DEFAULT ('Disponible'),
        CONSTRAINT PK_VEHICULOS PRIMARY KEY CLUSTERED (IdVehiculo),
        CONSTRAINT UQ_VEHICULOS_Placa UNIQUE (Placa),
        CONSTRAINT CK_VEHICULOS_PrecioDia CHECK (PrecioDia > 0),
        CONSTRAINT CK_VEHICULOS_Estado CHECK (Estado IN ('Disponible', 'Rentado'))
    );
END
GO

IF OBJECT_ID(N'dbo.ALQUILERES', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ALQUILERES (
        IdAlquiler  INT IDENTITY(1,1) NOT NULL,
        IdCliente   INT               NOT NULL,
        IdVehiculo  INT               NOT NULL,
        FechaInicio DATE              NOT NULL,
        FechaFin    DATE              NOT NULL,
        TotalPagar  DECIMAL(10, 2)    NOT NULL,
        CONSTRAINT PK_ALQUILERES PRIMARY KEY CLUSTERED (IdAlquiler),
        CONSTRAINT FK_ALQUILERES_CLIENTES FOREIGN KEY (IdCliente)
            REFERENCES dbo.CLIENTES (IdCliente),
        CONSTRAINT FK_ALQUILERES_VEHICULOS FOREIGN KEY (IdVehiculo)
            REFERENCES dbo.VEHICULOS (IdVehiculo),
        CONSTRAINT CK_ALQUILERES_Fechas CHECK (FechaFin >= FechaInicio),
        CONSTRAINT CK_ALQUILERES_TotalPagar CHECK (TotalPagar >= 0)
    );
END
GO

-- ============================================================================
-- 2. PROCEDIMIENTOS ALMACENADOS
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_ValidarUsuario
    @NombreUsuario VARCHAR(50),
    @Clave         VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.IdUsuario, u.NombreUsuario, u.Rol, u.Activo
    FROM dbo.USUARIOS AS u
    WHERE u.NombreUsuario = @NombreUsuario
      AND CAST(u.Clave AS VARBINARY(100)) = CAST(@Clave AS VARBINARY(100))
      AND u.Activo = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegistrarVehiculo
    @Placa     VARCHAR(15),
    @Marca     VARCHAR(50),
    @Modelo    VARCHAR(50),
    @Anio      INT,
    @PrecioDia DECIMAL(10, 2),
    @Estado    VARCHAR(20) = 'Disponible'
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.VEHICULOS (Placa, Marca, Modelo, Anio, PrecioDia, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @PrecioDia, @Estado);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdVehiculo;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ListarVehiculos
    @Estado VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT v.IdVehiculo, v.Placa, v.Marca, v.Modelo, v.Anio, v.PrecioDia, v.Estado
    FROM dbo.VEHICULOS AS v
    WHERE (@Estado IS NULL OR v.Estado = @Estado)
    ORDER BY v.IdVehiculo DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ActualizarVehiculo
    @IdVehiculo INT,
    @Placa      VARCHAR(15),
    @Marca      VARCHAR(50),
    @Modelo     VARCHAR(50),
    @Anio       INT,
    @PrecioDia  DECIMAL(10, 2),
    @Estado     VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.VEHICULOS
    SET Placa     = @Placa,
        Marca     = @Marca,
        Modelo    = @Modelo,
        Anio      = @Anio,
        PrecioDia = @PrecioDia,
        Estado    = @Estado
    WHERE IdVehiculo = @IdVehiculo;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_EliminarVehiculo
    @IdVehiculo INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.ALQUILERES WHERE IdVehiculo = @IdVehiculo)
    BEGIN
        RAISERROR('No se puede eliminar el vehículo porque tiene alquileres registrados.', 16, 1);
        RETURN;
    END

    DELETE FROM dbo.VEHICULOS
    WHERE IdVehiculo = @IdVehiculo;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegistrarAlquiler
    @IdCliente   INT,
    @IdVehiculo  INT,
    @FechaInicio DATE,
    @FechaFin    DATE,
    @TotalPagar  DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Estado VARCHAR(20);

    SELECT @Estado = Estado
    FROM dbo.VEHICULOS WITH (UPDLOCK, HOLDLOCK)
    WHERE IdVehiculo = @IdVehiculo;

    IF @Estado IS NULL
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('El vehículo no existe.', 16, 1);
        RETURN;
    END

    IF @Estado <> 'Disponible'
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('El vehículo no está disponible.', 16, 1);
        RETURN;
    END

    IF @FechaFin < @FechaInicio
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('La fecha de fin no puede ser menor a la de inicio.', 16, 1);
        RETURN;
    END

    IF @TotalPagar < 0
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('El total a pagar no puede ser negativo.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.ALQUILERES (IdCliente, IdVehiculo, FechaInicio, FechaFin, TotalPagar)
    VALUES (@IdCliente, @IdVehiculo, @FechaInicio, @FechaFin, @TotalPagar);

    DECLARE @IdAlquiler INT = CAST(SCOPE_IDENTITY() AS INT);

    UPDATE dbo.VEHICULOS
    SET Estado = 'Rentado'
    WHERE IdVehiculo = @IdVehiculo;

    COMMIT TRANSACTION;

    SELECT @IdAlquiler AS IdAlquiler;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ListarAlquileres
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.IdAlquiler,
        a.IdCliente,
        a.IdVehiculo,
        a.FechaInicio,
        a.FechaFin,
        a.TotalPagar,
        (c.Nombres + ' ' + c.Apellidos) AS NombreCliente,
        (v.Marca + ' ' + v.Modelo + ' - ' + v.Placa) AS DescripcionVehiculo
    FROM dbo.ALQUILERES AS a
    INNER JOIN dbo.CLIENTES AS c ON c.IdCliente = a.IdCliente
    INNER JOIN dbo.VEHICULOS AS v ON v.IdVehiculo = a.IdVehiculo
    ORDER BY a.IdAlquiler DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DevolverVehiculo
    @IdVehiculo INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.VEHICULOS
    SET Estado = 'Disponible'
    WHERE IdVehiculo = @IdVehiculo;
END
GO

-- ============================================================================
-- 3. DATOS INICIALES
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.USUARIOS WHERE NombreUsuario = 'admin')
BEGIN
    INSERT INTO dbo.USUARIOS (NombreUsuario, Clave, Rol, Activo)
    VALUES ('admin', '1234', 'Administrador', 1);
END
GO
