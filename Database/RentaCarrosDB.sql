CREATE DATABASE RentaCarrosDB;
GO

USE RentaCarrosDB;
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
