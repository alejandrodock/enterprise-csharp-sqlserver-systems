create database videoclub_2doP
use videoclub_2doP
go
create table peliculas (
	Id_pelicula int primary key not null,
	Titulo nchar(40),
	A�o int,
	Critica nchar(40),
	Caratula nchar(40),
)

create table Copias (
	N_copia int primary key not null,
	Deterriorada nchar(10),
	Formato  nchar(10),
	Id_pelicula int foreign key (Id_pelicula) references peliculas,

	precio_alq int,
)


create table clientes (
	cod_cliente nchar(10) primary key not null,
	ci int,
	nombre  nchar(20),
	apellido nchar(20),
	apellido2 nchar(20),
	direccion nchar(20),
	gmail nchar(40),
)
create table prestamos (
	id_prestamos  int primary key not null,
	fecha_prestamo date,
	fecha_tope  date,
	fecha_entrega date,
	cod_cliente nchar(10) foreign key (cod_cliente) references clientes,
	N_copia int foreign key (N_copia) references Copias,

)
 insert into peliculas values (101,'Avatar',2019,'Cuidado ambiental','La invasion')
 insert into peliculas values (102,'La invitacion',2020,'Terror','the invitation')
 insert into peliculas values (103,'No te preocupes',2020,'Romance','El amor es vital')
 insert into peliculas values (104,'El poder de la mente',2022,'Control','Control Mental')
 insert into peliculas values (105,'Rock dog',2019,'Infantil','Rockeando')

 --para borrar una fila de la tabla delete from prestamos where id_prestamos=111
 insert into Copias values (3,'No','2d',103,3)
 insert into Copias values (2,'Si','3d',103,5)
 insert into Copias values (5,'Si','4K',104,5)

 insert into clientes values ('cli01',342988,'Juan','Perez','Mamani','Av. Vasquez','sample.contact@example.com')
 insert into clientes values ('cli02',257012,'Jose','Paco','Quenta','Av. Vargas','sample.contact@example.com')
 insert into clientes values ('cli03',331187,'Maria','Patzi','Ormachea','c. Corocoro','sample.contact@example.com')



  insert into prestamos values (111,'14/02/2023','19/02/2023','16/02/2023','cli02',5)
  insert into prestamos values (222,'19/02/2023','24/02/2023','22/02/2023','cli01',5)
  insert into prestamos values (333,'26/02/2023','01/03/2023','28/02/2023','cli02',2)
  insert into prestamos values (444,'03/03/2023','08/03/2023','08/03/2023','cli03',3)
  

  select*from peliculas  
  select*from Copias
  select*from prestamos
  select*from clientes


  --pregunta1: realizar un scrip para calcular el area de un circulo de radio 3-
  DECLARE @Radio FLOAT;
SET @Radio = 3;
DECLARE @Area FLOAT;
SET @Area = 3.1416 * (@Radio*@Radio);
PRINT 'El �rea del c�rculo con radio ' + CAST(@Radio AS VARCHAR) + ' es ' + CAST(@Area�AS�VARCHAR);
-- otra forma de mostrar SELECT @Area AS�AreaDelCirculo;


--pregunta 2:listar el nombre del cliente si la copia esta deteriorada o no y la fecha de prestamo de los prestamos donde la fecha tope eta entre 19 y 24 de febrero
select *from clientes
select *from Copias
select *from prestamos
SELECT c.nombre, pc.Deterriorada, p.fecha_prestamo
FROM prestamos AS p
JOIN Copias AS pc ON p.N_copia = pc.N_copia
JOIN clientes AS c ON p.cod_cliente = c.cod_cliente
WHERE p.fecha_tope BETWEEN '2023-02-19' AND '2023-02-24' AND pc.Deterriorada�=�'Si';

--pregunta 3: realizar una funsion paraa calcular el menor de los precios de alquiler de la tabla copias
--pregunta 4: realizar una funsion para encontrar el nombre del cliente donde su apellido1 es introducido por parametro
--pregunta 5: realizar la funsion paara que me devuelva los registros de todas la peliculas cuyo a�o sea intrducida por parametro



