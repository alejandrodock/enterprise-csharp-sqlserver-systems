--CREACION DE LA BASE DE DATOS

CREATE DATABASE DB_TIENDAMILITAR

--ACCEDEMOS A LA BASE DE DATOS

USE DB_TIENDAMILITAR



CREATE TABLE ADMINISTRADORES_SISTEMA (

	IDAdmin int primary key IDENTITY(1, 1),
	Nombre varchar(50),
	Apellido varchar(50),
	Departamento varchar(50),
	Usuario varchar(50),
	Contrase�a varchar(50)

)


INSERT INTO ADMINISTRADORES_SISTEMA (Nombre , Apellido , Departamento , Usuario, Contrase�a)
VALUES ('Ivan ' ,'Mendoza ' ,'La Paz' ,' ivanmaster' ,'ivanmaster'),
	   ('Armando' ,'Casas' ,'La Paz' ,'armandomaster' ,'armandomaster'),
	   ('Esteban' ,'Quito' ,'La Paz' ,'estebanmaster' ,'estebanmaster');


--CREACION DE TABLAS

CREATE TABLE EMPLEADOS (

	IDEmpleado int primary key IDENTITY(1, 1),
	CIEmpleado int ,
	NombreEmpleado varchar(50),
	Apellido varchar(50),
	Cargo varchar(50),
	Departamento varchar(50),
	Usuario varchar(50),
	Contrase�a varchar(50)

)
-- Insertar datos 
INSERT INTO EMPLEADOS (CIEmpleado, NombreEmpleado, Apellido, Cargo, Departamento, Usuario, Contrase�a)
VALUES (8248384, 'Juan', 'P�rez', 'Gerente', 'La Paz', 'Jperez','jperez'),
       (14229290, 'Mar�a', 'L�pez', 'Analista', 'La Paz', 'Mlopez', 'mlopez'),
	   (13453466, 'Ivan', 'Mendoza', 'Vendedor', 'La Paz', 'Ivanmend1','ivan1'),
	   (14229299, 'Armando', 'L�pez', 'Vendedor', 'La Paz', 'Armando1', 'ivan1'),
       (9101543, 'Pedro', 'G�mez', 'Desarrollador', 'La Paz', 'Pgomez', 'pgomez');




CREATE TABLE REGISTRO_DE_INGRESO_EMPLEADOS (

	IDInicioSesion int primary key IDENTITY(1, 1),
	IDEmpleado int REFERENCES EMPLEADOS(IDEmpleado),
	Usuario varchar(50),
	Contrase�a varchar(50),
	Cargo varchar(50),
	FechaRegistro varchar(50),
	HoraRegistro varchar(50)
	
)


--  Crear la tabla de Clientes
CREATE TABLE Clientes (
    IDCliente int PRIMARY KEY IDENTITY(1, 1),
	CICliente int,
    NombreCliente varchar(50) NOT NULL,
    Apellido varchar(50) NOT NULL,
    Direccion varchar(100) NOT NULL,
    Foto varbinary(MAX),
);



-- Crear la tabla de Categorias
CREATE TABLE Categorias (
    IDCategoria int PRIMARY KEY IDENTITY(1, 1),
    NombreCategoria varchar(50) NOT NULL
);

-- Crear la tabla de Proveedores
CREATE TABLE Proveedores (
    IDProveedor int PRIMARY KEY IDENTITY(1, 1),
    NombreProveedor varchar(50) NOT NULL,
    Contacto varchar(50),
    Telefono varchar(20),
    Direccion varchar(100),
    Email varchar(50),
    -- Otros campos relevantes
);


-- Insertar datos 
INSERT INTO Proveedores(NombreProveedor,Contacto, Telefono ,Direccion, Email)
VALUES ('Manaco', 'Luis Vedia', '65231234', 'Zona Rurrenabaque - Calle Alamos #343', 'sample.contact@example.com'),
       ('Bata', 'Esteban Quito', '75565634', 'Zona Vega - Calle Lourdes #1023', 'sample.contact@example.com'),
	   ('American', 'Susana Vargas','75945349','Ex Tranca - Calle Ayacucho #10', 'sample.contact@example.com'),
	   ('Lacoste', 'Edilson Ormachea','72636227', 'Zona Esperanza - Calle Mercado #123','sample.contact@example.com'),
	   ('Diego"s', 'Maria Rios', '72434733', 'Zona Portada - Calle America #453', 'sample.contact@example.com');
	   


-- Crear la tabla de Productos
CREATE TABLE Productos (
    IDProducto int PRIMARY KEY IDENTITY(1, 1),
    Nombre varchar(50) NOT NULL,
    Descripcion varchar(200),
    Precio decimal(10, 2) NOT NULL,
    IDCategoria int REFERENCES Categorias(IDCategoria),
	NombreCategoria varchar(50) NOT NULL,
    IDProveedor int REFERENCES Proveedores(IDProveedor),
	NombreProveedor varchar(50) NOT NULL,
    Stock int NOT NULL,
	Foto varbinary(MAX),
    -- Otros campos relevantes
);

-- Crear la tabla de Ventas
CREATE TABLE Ventas (
    IDVenta int PRIMARY KEY IDENTITY(1, 1),
    FechaVenta datetime NOT NULL,
	IDCliente int  FOREIGN KEY references Clientes(IDCliente),
    CICliente varchar(50) NOT NULL,
	Total decimal(10, 2) NOT NULL,
    -- Otros campos relevantes
);


-- Crear la tabla de DetalleVenta
CREATE TABLE DetalleVenta (
    IDDetalleVenta int PRIMARY KEY IDENTITY(1, 1),
    IDVenta int REFERENCES Ventas(IDVenta),
    IDProducto int REFERENCES Productos(IDProducto),
	IDCliente int REFERENCES Clientes(IDCliente),
	IDEmpleado int FOREIGN KEY references EMPLEADOS(IDEmpleado),
	CIEmpleado int ,
	NombreCliente varchar(50),
    Cantidad int NOT NULL,
    PrecioUnitario decimal(10, 2) NOT NULL,
    -- Otros campos relevantes
);




--ELIMINACION DE TABLAS 

-- Desactivar restricciones de clave for�nea temporalmente
EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';

-- Eliminar tablas en orden inverso al de creaci�n
DROP TABLE IF EXISTS DetalleVenta;
DROP TABLE IF EXISTS Ventas;
DROP TABLE IF EXISTS Productos;
DROP TABLE IF EXISTS EMPLEADOS;
DROP TABLE IF EXISTS Proveedores;
DROP TABLE IF EXISTS Categorias;
DROP TABLE IF EXISTS Clientes;
DROP TABLE IF EXISTS Usuarios;

DROP TABLE IF EXISTS REGISTRO_DE_INGRESO_EMPLEADOS;

-- Activar restricciones de clave for�nea
EXEC sp_MSforeachtable 'ALTER TABLE ? CHECK CONSTRAINT ALL';



--LISTAR TABLAS


SELECT * FROM EMPLEADOS;
SELECT * FROM REGISTRO_DE_INGRESO_EMPLEADOS;
SELECT * FROM Clientes;
SELECT * FROM Categorias;
SELECT * FROM Productos;
SELECT * FROM Proveedores;
SELECT * FROM Ventas;
SELECT * FROM DetalleVenta;




