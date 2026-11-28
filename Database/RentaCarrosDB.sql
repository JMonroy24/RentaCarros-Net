-- Importar en MySQL 8.0.16+ o MariaDB 10.2.1+ (XAMPP / phpMyAdmin).
-- Se conservan los datos existentes al volver a importar el script.
CREATE DATABASE IF NOT EXISTS RentaCarrosDB
    CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE RentaCarrosDB;

CREATE TABLE IF NOT EXISTS USUARIOS (
    IdUsuario     INT NOT NULL AUTO_INCREMENT,
    NombreUsuario VARCHAR(50) NOT NULL,
    Clave         VARCHAR(100) NOT NULL,
    Rol           VARCHAR(30) NOT NULL DEFAULT 'Administrador',
    Activo        TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT PK_USUARIOS PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_USUARIOS_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT CK_USUARIOS_Activo CHECK (Activo IN (0, 1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS CLIENTES (
    IdCliente INT NOT NULL AUTO_INCREMENT,
    DUI       VARCHAR(10) NOT NULL,
    Nombres   VARCHAR(60) NOT NULL,
    Apellidos VARCHAR(60) NOT NULL,
    Telefono  VARCHAR(15) NOT NULL,
    Licencia  VARCHAR(20) NOT NULL,
    CONSTRAINT PK_CLIENTES PRIMARY KEY (IdCliente),
    CONSTRAINT UQ_CLIENTES_DUI UNIQUE (DUI),
    CONSTRAINT UQ_CLIENTES_Licencia UNIQUE (Licencia)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS VEHICULOS (
    IdVehiculo INT NOT NULL AUTO_INCREMENT,
    Placa      VARCHAR(15) NOT NULL,
    Marca      VARCHAR(50) NOT NULL,
    Modelo     VARCHAR(50) NOT NULL,
    Anio       INT NOT NULL,
    PrecioDia  DECIMAL(10, 2) NOT NULL,
    Estado     VARCHAR(20) NOT NULL DEFAULT 'Disponible',
    CONSTRAINT PK_VEHICULOS PRIMARY KEY (IdVehiculo),
    CONSTRAINT UQ_VEHICULOS_Placa UNIQUE (Placa),
    CONSTRAINT CK_VEHICULOS_PrecioDia CHECK (PrecioDia > 0),
    CONSTRAINT CK_VEHICULOS_Estado CHECK (Estado IN ('Disponible', 'Rentado'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ALQUILERES (
    IdAlquiler  INT NOT NULL AUTO_INCREMENT,
    IdCliente   INT NOT NULL,
    IdVehiculo  INT NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin    DATE NOT NULL,
    TotalPagar  DECIMAL(10, 2) NOT NULL,
    CONSTRAINT PK_ALQUILERES PRIMARY KEY (IdAlquiler),
    CONSTRAINT FK_ALQUILERES_CLIENTES FOREIGN KEY (IdCliente)
        REFERENCES CLIENTES (IdCliente) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT FK_ALQUILERES_VEHICULOS FOREIGN KEY (IdVehiculo)
        REFERENCES VEHICULOS (IdVehiculo) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT CK_ALQUILERES_Fechas CHECK (FechaFin >= FechaInicio),
    CONSTRAINT CK_ALQUILERES_TotalPagar CHECK (TotalPagar >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

DELIMITER $$

DROP PROCEDURE IF EXISTS sp_ValidarUsuario $$
CREATE PROCEDURE sp_ValidarUsuario(
    IN p_NombreUsuario VARCHAR(50),
    IN p_Clave VARCHAR(100)
)
BEGIN
    SELECT u.IdUsuario, u.NombreUsuario, u.Rol, u.Activo
    FROM USUARIOS AS u
    WHERE u.NombreUsuario = p_NombreUsuario
      AND CAST(u.Clave AS BINARY) = CAST(p_Clave AS BINARY)
      AND u.Activo = 1;
END $$

DROP PROCEDURE IF EXISTS sp_RegistrarVehiculo $$
CREATE PROCEDURE sp_RegistrarVehiculo(
    IN p_Placa VARCHAR(15),
    IN p_Marca VARCHAR(50),
    IN p_Modelo VARCHAR(50),
    IN p_Anio INT,
    IN p_PrecioDia DECIMAL(10, 2),
    IN p_Estado VARCHAR(20)
)
BEGIN
    INSERT INTO VEHICULOS (Placa, Marca, Modelo, Anio, PrecioDia, Estado)
    VALUES (p_Placa, p_Marca, p_Modelo, p_Anio, p_PrecioDia, p_Estado);

    SELECT LAST_INSERT_ID() AS IdVehiculo;
END $$

DROP PROCEDURE IF EXISTS sp_ListarVehiculos $$
CREATE PROCEDURE sp_ListarVehiculos(IN p_Estado VARCHAR(20))
BEGIN
    SELECT v.IdVehiculo, v.Placa, v.Marca, v.Modelo, v.Anio, v.PrecioDia, v.Estado
    FROM VEHICULOS AS v
    WHERE p_Estado IS NULL OR v.Estado = p_Estado
    ORDER BY v.IdVehiculo DESC;
END $$

DROP PROCEDURE IF EXISTS sp_ActualizarVehiculo $$
CREATE PROCEDURE sp_ActualizarVehiculo(
    IN p_IdVehiculo INT,
    IN p_Placa VARCHAR(15),
    IN p_Marca VARCHAR(50),
    IN p_Modelo VARCHAR(50),
    IN p_Anio INT,
    IN p_PrecioDia DECIMAL(10, 2),
    IN p_Estado VARCHAR(20)
)
BEGIN
    UPDATE VEHICULOS
    SET Placa = p_Placa,
        Marca = p_Marca,
        Modelo = p_Modelo,
        Anio = p_Anio,
        PrecioDia = p_PrecioDia,
        Estado = p_Estado
    WHERE IdVehiculo = p_IdVehiculo;
END $$

DROP PROCEDURE IF EXISTS sp_EliminarVehiculo $$
CREATE PROCEDURE sp_EliminarVehiculo(IN p_IdVehiculo INT)
BEGIN
    -- La llave foránea impide eliminar vehículos con alquileres registrados.
    DELETE FROM VEHICULOS WHERE IdVehiculo = p_IdVehiculo;
END $$

DROP PROCEDURE IF EXISTS sp_RegistrarAlquiler $$
CREATE PROCEDURE sp_RegistrarAlquiler(
    IN p_IdCliente INT,
    IN p_IdVehiculo INT,
    IN p_FechaInicio DATE,
    IN p_FechaFin DATE,
    IN p_TotalPagar DECIMAL(10, 2)
)
BEGIN
    DECLARE v_Estado VARCHAR(20) DEFAULT NULL;
    DECLARE v_IdAlquiler INT;
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    -- El bloqueo evita que dos conexiones renten simultáneamente el mismo vehículo.
    SELECT Estado INTO v_Estado
    FROM VEHICULOS
    WHERE IdVehiculo = p_IdVehiculo
    FOR UPDATE;

    IF v_Estado IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'El vehículo no existe.';
    END IF;

    IF v_Estado <> 'Disponible' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'El vehículo no está disponible.';
    END IF;

    IF p_FechaFin < p_FechaInicio THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'La fecha de fin no puede ser menor a la de inicio.';
    END IF;

    IF p_TotalPagar < 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'El total a pagar no puede ser negativo.';
    END IF;

    INSERT INTO ALQUILERES (IdCliente, IdVehiculo, FechaInicio, FechaFin, TotalPagar)
    VALUES (p_IdCliente, p_IdVehiculo, p_FechaInicio, p_FechaFin, p_TotalPagar);

    SET v_IdAlquiler = LAST_INSERT_ID();

    UPDATE VEHICULOS SET Estado = 'Rentado' WHERE IdVehiculo = p_IdVehiculo;

    COMMIT;

    SELECT v_IdAlquiler AS IdAlquiler;
END $$

DROP PROCEDURE IF EXISTS sp_ListarAlquileres $$
CREATE PROCEDURE sp_ListarAlquileres()
BEGIN
    SELECT a.IdAlquiler, a.IdCliente, a.IdVehiculo,
           a.FechaInicio, a.FechaFin, a.TotalPagar,
           CONCAT(c.Nombres, ' ', c.Apellidos) AS NombreCliente,
           CONCAT(v.Marca, ' ', v.Modelo, ' - ', v.Placa) AS DescripcionVehiculo
    FROM ALQUILERES AS a
    INNER JOIN CLIENTES AS c ON c.IdCliente = a.IdCliente
    INNER JOIN VEHICULOS AS v ON v.IdVehiculo = a.IdVehiculo
    ORDER BY a.IdAlquiler DESC;
END $$

DROP PROCEDURE IF EXISTS sp_DevolverVehiculo $$
CREATE PROCEDURE sp_DevolverVehiculo(IN p_IdVehiculo INT)
BEGIN
    UPDATE VEHICULOS SET Estado = 'Disponible' WHERE IdVehiculo = p_IdVehiculo;
END $$

DELIMITER ;

-- Usuario de prueba; al reimportar no se sobrescriben credenciales existentes.
INSERT INTO USUARIOS (NombreUsuario, Clave, Rol, Activo)
SELECT 'admin', '1234', 'Administrador', 1
WHERE NOT EXISTS (SELECT 1 FROM USUARIOS WHERE NombreUsuario = 'admin');
