
create database base_de_datos_para_trabajo_BDA
use base_de_datos_para_trabajo_BDA


create table detergen(
codD int primary key not null,
envase nchar(10),
capacidad decimal(5,2),
stock int
)

create table agencia(
codA int primary key not null,
nombre varchar (20),
cif varchar(20),
localidad varchar(20)
)

create table empleado(
codE int primary key not null,
nombre varchar(30),
sueldo int
)

create table repartos(
fecha date,
cantidad int,
codE int foreign key (codE) references empleado,
codA int foreign key (codA) references agencia,
codD int foreign key (codD) references detergen
)

--ADICIONAR REGISTROS EN LAS TABLAS
insert into detergen values (1,'Botella',0.2,3600)
insert into detergen values (2,'Botella',0.33,1200)
insert into detergen values (3,'lata',0.33,2400)
insert into detergen values (4,'Botella',1,288)
insert into detergen values (5,'Barril',60,30)

insert into agencia values (001,'El Alto','11111111X','Villa Botijo')
insert into agencia values (002,'Garzilazo','22222222Y','Villa Botijo')
insert into agencia values (003,'Sopocachi',null,'Las Ranas')
insert into agencia values (004,'Sur','33333333Z','La esponja')

insert into empleado values (1,'Prudencio CAminero',120000)
insert into empleado values (2,'Vicente Merario',110000)
insert into empleado values (3,'VAlentin Siempre',100000)

insert into repartos values ('21/10/05',240,1,1,1)
insert into repartos values ('21/10/05',48,1,1,2)
insert into repartos values ('22/10/05',60,1,2,3)
insert into repartos values ('22/10/05',4,1,4,5)
insert into repartos values ('22/10/05',48,2,2,3)
insert into repartos values ('23/10/05',2,2,2,5)
insert into repartos values ('23/10/05',480,2,4,1)
insert into repartos values ('24/10/05',72,2,4,2)
insert into repartos values ('24/10/05',48,3,3,3)
insert into repartos values ('25/10/05',20,3,3,4)



select * from repartos
select * from agencia
select * from detergen
select * from empleado

--trabajo 1 bda
--1.Calcular el producto de dos n�meros y adicional lo otro
select'28* 3+2' As [operacion],28*3+2 As[resultado]

--2. obtener el cociente y el residuo de un n�mero que divide a otro
select'29/2' As [operacion],29/2 As[cociente],29%3 As [residuo]

--3 calcular la edad de una persona
select '2023-1980' as [operacion], 2023-1980 As edad

--4 realizar un script para introducir nombre y edad de una persona y mostrar�en�pantalla
declare
@a int=40,
@b char(5)='doris'
begin

print 'la edad de '+@b+' es '
print @a
end

--5. realizar un script para calcular la edad de una empresa no usando variables
declare @aa int,@an int,@edad int
set @aa=2016
set @an=1990
------calculo de la edad
set @edad=@aa-@an
------ resultado
select @edad As [resultado_edad]

--6. calcular el �rea de un cuadrado
declare @lado int
declare @area int
----------asignacion de variables--
set @lado=4
-------calcular el area---
set @area=@lado*@lado
select @area As [resultado_area_cuadrado]

--7. Realizar un script para mostrar registros con envase Igual a
declare @env nchar(10 )='Botella'
begin 
select*from detergen where envase=@env
print 'hola clase'
end

--8. Realizar un script para introducir un registro a la tabla detergentes
DECLARE
@nro int=77,
@env1 nchar(10)='pilfrut',
@cap decimal(5,2)=10.00,
@sto int=1000
begin
if exists (select *from detergen where codD=@nro)
begin
print 'registro existente'
end
else
begin
insert into detergen values (@nro,@env1, @cap,@sto)
end
end
select*from detergen

--9. Realizar un script para almacenar una variable la localidad de una agencia cuyo nombre es la sentencia para mostrar la localidad
declare @local varchar (15)
-----consulta
select @local=localidad from agencia where nombre ='Sopocachi'
-----mostrar el resultado de la consulta
select'Sopocachi'As nombre ,@local As localidad

--10. Realizar un script para almacenar una variable el stock mayor de un detergente cuyo envase es botella usar la sentencia select para mostrar el stock mayor
declare @mayor int 
select @mayor=max(stock)from detergen where envase ='Botella'
----mostrar resultado
select 'Botella' As envase ,@mayor As mayor

--11. Construir un script que permite eliminar un registro a la tabla agencias si este existe imprimir registro existente y eliminarla si no debe imprimir registro no existente
declare @codA int=5
if exists(select*from agencia where codA=@codA)
begin
print('registro existente ')
delete from agencia where codA=@codA
end
else
begin
print('registro no existe')
end

select*from agencia
--12. Realizar un script para concluir que es un buen sueldo si gana 120000 sueldo regular si gana 110,000 y no escribir en la columna observaciones nada�si�es�100000
select +
case sueldo
when 120000 then 'sueldo malo'
when 110000 then 'sueldo regular'
else ' '
end
As [observaciones ] from empleado
select*from empleado
--13.Realizar un script para cambiar el mes de la fecha de repartos�a�literal
select fecha from repartos
select fecha, cast(DAY(fecha)AS char (2))+
case MONTH(fecha)
when 1 then ' ENERO '
when 2 then ' FEBRERO '
when 3 then ' MARZO '
when 4 then ' ABRIL '
when 5 then ' MAYO '
when 6 then ' JUNIO '
when 7 then ' JULIO '
when 8 then ' AGOSTO '
when 9 then ' SEPTIEMBRE '
when 10 then ' OCTUBRE '
when 11 then  'NOVIEMBRE '
when 12 then ' DICIEMBRE '
end
+ cast(year(fecha)As char (4)) AS [TEXTO] from repartos
