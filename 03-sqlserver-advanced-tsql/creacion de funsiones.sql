-- Cuando creas una tabla no puedes  crear otra con el mismo nombre entonces el alter alteras la tabla

alter FUNCTION suma
(
	@a int,@b int, @d int
)
RETURNS int
AS
BEGIN
	-- Declare the return variable here
	DECLARE 
	@c int 
set @c=@a+@b+ @d
	RETURN @c

END
GO

select dbo.suma(4,8,2)
-- crear una funsion pra introducir el a�o de nac y obtener la edad


CREATE FUNCTION edad
(
	@e int
)
RETURNS int
AS
BEGIN
	-- Declare the return variable here
	DECLARE 
	@f int 

set @f=2023-@e
	RETURN @f

END
GO

select dbo.edad(1997)

-- hallar el area de un rectangulo,para decimales usa la funsion de decimal el 10 es cuantos numero almacena y el 2 es cuantos numeros muestra
alter FUNCTION area_rectangulo 
(
	@base decimal(10,2),@altura decimal(10,2)
)
RETURNS decimal(10,2)
AS
BEGIN

	DECLARE 
	@area decimal(10,2) 

set @area=@base*@altura
	RETURN @area

END
GO

select dbo.area_rectangulo(4.5,6.8)

-- para ver el mayor de la tabla habitacion

select @may=max(num_camas)from habitacion

	RETURN @may

END
GO
select* from habitacion
select* from huesped
select dbo.mayor()

--crear una funsion para contar los huespedes con nacionalidad introducida por parametrp

alter FUNCTION conteo_huesped 
( 
@nacion nvarchar(50)
)
RETURNS int
AS
BEGIN

	DECLARE 
	@cont int
		
select @cont=count(*) from huesped where nacionalidad =@nacion

	RETURN @cont
END
GO
select* from habitacion
select* from huesped
select dbo.conteo_huesped('chilena')

--crear una funsion para contarla cantidad de huespedes cuyo apellido empieze con la letra introducida por parametro y nacionalidad introducida por parametro
alter FUNCTION conteo_huesped_dos 
( 
@nacioni nvarchar(50),@apellido nvarchar(1)
)
RETURNS int
AS
BEGIN

	DECLARE 
	@cont int
		
select @cont=count(*) from huesped where nacionalidad =@nacioni and left (apellido_materno,1) =@apellido

	RETURN @cont
END
GO
select* from habitacion
select* from huesped
select dbo.conteo_huesped_dos('chilena','m')

