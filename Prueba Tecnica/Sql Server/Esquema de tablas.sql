
--Creacion de base de datos
CREATE DATABASE db_Market;

use db_Market;

--Creacion de tablas
CREATE TABLE Productos
(
	Id INT PRIMARY KEY IDENTITY(1,1),
	Nombre VARCHAR(50) NOT NULL,
	Precio decimal(10,2) NOT NULL,
	Stock INT NOT NULL
)

CREATE TABLE Clientes
(
	Id INT PRIMARY KEY IDENTITY(1,1),
	Nombre VARCHAR(50) NOT NULL,
	Email VARCHAR(50) NOT NULL
)

CREATE TABLE Ventas
(
	Id INT PRIMARY KEY IDENTITY(1,1),
	Fecha DATETIME,
	ClienteId INT,
	CONSTRAINT fk_Cliente FOREIGN KEY (ClienteId) REFERENCES Clientes (Id),
)

CREATE TABLE DetalleVenta
(
	id INT PRIMARY KEY IDENTITY(1,1),
	VentaId INT,
	ProductoId INT,
	Cantidad INT,
	PrecioUnitario decimal,
	CONSTRAINT fk_Venta FOREIGN KEY (VentaId) REFERENCES Ventas (Id),
	CONSTRAINT fk_Producto FOREIGN KEY (ProductoId) REFERENCES Productos (Id)
)

ALTER TABLE DetalleVenta ALTER COLUMN PrecioUnitario decimal;