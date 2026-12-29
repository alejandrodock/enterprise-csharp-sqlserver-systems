create database videoclub
use videoclub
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
	direccion nchar(20),
	gmail nchar(30),
)
create table prestamos (
	id_prestamos  int primary key not null,
	fecha_prestamo date,
	fecha_tope  date,
	fecha_entrega date,
	cod_cliente nchar(10) foreign key (cod_cliente) references clientes,
	N_copia int foreign key (N_copia) references Copias,

)



