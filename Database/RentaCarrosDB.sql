-- ============================================================================
-- Base de Datos: RentaCarrosDB
-- Motor: Microsoft SQL Server
-- Descripción: Script de creación de tablas, restricciones y procedimientos
--              almacenados para el sistema de Renta de Carros.
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'RentaCarrosDB')
BEGIN
    CREATE DATABASE RentaCarrosDB;
END
GO

USE RentaCarrosDB;
GO

-- ============================================================================
-- 1. TABLAS (Según Diagrama Entidad-Relación)
-- ============================================================================

IF OBJECT_ID(N'dbo.ALQUILERES', N'U') IS NOT NULL DROP TABLE dbo.ALQUILERES;
IF OBJECT_ID(N'dbo.VEHICULOS', N'U') IS NOT NULL DROP TABLE dbo.VEHICULOS;
IF OBJECT_ID(N'dbo.CLIENTES', N'U') IS NOT NULL DROP TABLE dbo.CLIENTES;
IF OBJECT_ID(N'dbo.USUARIOS', N'U') IS NOT NULL DROP TABLE dbo.USUARIOS;
GO

CREATE TABLE dbo.USUARIOS (
    IdUsuario     INT IDENTITY(1,1) NOT NULL,
    NombreUsuario VARCHAR(50)       NOT NULL,
    Clave         VARCHAR(100)      NOT NULL,
    Rol           VARCHAR(30)       NOT NULL CONSTRAINT DF_USUARIOS_Rol DEFAULT ('Administrador'),
    Activo        BIT               NOT NULL CONSTRAINT DF_USUARIOS_Activo DEFAULT (1),
    CONSTRAINT PK_USUARIOS PRIMARY KEY CLUSTERED (IdUsuario),
    CONSTRAINT UQ_USUARIOS_NombreUsuario UNIQUE (NombreUsuario)
);
GO

-- Usuario administrador por defecto para pruebas de FrmLogin
INSERT INTO dbo.USUARIOS (NombreUsuario, Clave, Rol)
VALUES ('admin', '1234', 'Administrador');
GO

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
GO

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
GO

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
GO

-- ============================================================================
-- 2. PROCEDIMIENTOS ALMACENADOS
-- ============================================================================

-- ----------------------------------------------------------------------------
-- sp_RegistrarVehiculo: Insertar un carro nuevo
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarVehiculo
    @Placa      VARCHAR(15),
    @Marca      VARCHAR(50),
    @Modelo     VARCHAR(50),
    @Anio       INT,
    @PrecioDia  DECIMAL(10, 2),
    @Estado     VARCHAR(20) = 'Disponible'
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.VEHICULOS (Placa, Marca, Modelo, Anio, PrecioDia, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @PrecioDia, @Estado);

    SELECT SCOPE_IDENTITY() AS IdVehiculo;
END
GO

-- ----------------------------------------------------------------------------
-- sp_ActualizarVehiculo: Modificar datos o cambiar estado (Disponible / Rentado)
-- ----------------------------------------------------------------------------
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

-- ----------------------------------------------------------------------------
-- sp_EliminarVehiculo: Dar de baja un carro
-- ----------------------------------------------------------------------------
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

-- ----------------------------------------------------------------------------
-- sp_ListarVehiculos: Consultar vehículos (opcionalmente filtrados por estado)
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ListarVehiculos
    @Estado VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdVehiculo, Placa, Marca, Modelo, Anio, PrecioDia, Estado
    FROM dbo.VEHICULOS
    WHERE (@Estado IS NULL OR Estado = @Estado)
    ORDER BY IdVehiculo DESC;
END
GO

-- ----------------------------------------------------------------------------
-- sp_RegistrarAlquiler: Guarda el alquiler y actualiza automáticamente el estado
--                       del vehículo a 'Rentado' dentro de una transacción.
-- ----------------------------------------------------------------------------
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

    -- Verificar que el vehículo exista y esté disponible
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.VEHICULOS WITH (UPDLOCK, HOLDLOCK)
        WHERE IdVehiculo = @IdVehiculo AND Estado = 'Disponible'
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('El vehículo seleccionado no está disponible para alquiler.', 16, 1);
        RETURN;
    END

    -- Insertar el registro del alquiler
    INSERT INTO dbo.ALQUILERES (IdCliente, IdVehiculo, FechaInicio, FechaFin, TotalPagar)
    VALUES (@IdCliente, @IdVehiculo, @FechaInicio, @FechaFin, @TotalPagar);

    DECLARE @IdAlquiler INT = SCOPE_IDENTITY();

    -- Actualizar automáticamente el estado del vehículo a 'Rentado'
    UPDATE dbo.VEHICULOS
    SET Estado = 'Rentado'
    WHERE IdVehiculo = @IdVehiculo;

    COMMIT TRANSACTION;

    SELECT @IdAlquiler AS IdAlquiler;
END
GO

-- ----------------------------------------------------------------------------
-- sp_ListarAlquileres: Consultar historial de alquileres con datos de cliente y vehículo
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ListarAlquileres
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.IdAlquiler,
        a.IdCliente,
        (c.Nombres + ' ' + c.Apellidos) AS NombreCliente,
        c.DUI,
        a.IdVehiculo,
        (v.Marca + ' ' + v.Modelo + ' (' + v.Placa + ')') AS DescripcionVehiculo,
        a.FechaInicio,
        a.FechaFin,
        a.TotalPagar
    FROM dbo.ALQUILERES a
    INNER JOIN dbo.CLIENTES c ON a.IdCliente = c.IdCliente
    INNER JOIN dbo.VEHICULOS v ON a.IdVehiculo = v.IdVehiculo
    ORDER BY a.IdAlquiler DESC;
END
GO

-- ----------------------------------------------------------------------------
-- sp_DevolverVehiculo: Cambia el estado del vehículo nuevamente a 'Disponible'
-- ----------------------------------------------------------------------------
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

-- ----------------------------------------------------------------------------
-- sp_ValidarUsuario: Valida credenciales para FrmLogin
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ValidarUsuario
    @NombreUsuario VARCHAR(50),
    @Clave         VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdUsuario, NombreUsuario, Rol, Activo
    FROM dbo.USUARIOS
    WHERE NombreUsuario = @NombreUsuario
      AND Clave = @Clave
      AND Activo = 1;
END
GO
