create database ventas
use ventas
go
create table clientes (
	ci int primary key not null,
	nombre  nchar(40),
	edad int
)
insert into clientes values (341010,'Juan',30)
insert into clientes values (312531,'Pedro',15)
select *from clientes
