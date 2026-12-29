--las funsiones escalares solo muestran un valor
--AHORA PARA QUE ME RETORNE TABLA ES DE LA SIGUENTE FORMA:
--funciones en tablas

--ej 1 crea una funcion donde muestre la tabla donde debuelva la tabla de la nacionalidad sea introducida por parametro
ALTER FUNCTION clientes (@nar nvarchar(50))
RETURNS TABLE 
AS
RETURN 
(

	SELECT * from huesped where @nar=nacionalidad 
)
GO
select *from clientes ('boliviana')
select* from huesped
select* from hospedaje
select* from hotel
--1 mostrar la tabla de hotel donde el nombre sea introducido por parametro
CREATE FUNCTION ej1 (@nom nvarchar(50))
RETURNS TABLE 
AS
RETURN 
(

	SELECT * from hotel where @nom=nombre
)
GO
select *from ej1 ('prado')

--2 mostrar la tabla donde su cod hospedaje sea introducido por parametr
ALTER FUNCTION ej2 (@cod int)
RETURNS TABLE 
AS
RETURN 
(

	SELECT * from hospedaje where @cod=cod_hospedaje
)
GO
select *from ej2 (1)

--3 mostrar la tabla donde su fecha de ingresso de hospedaje sea introducida por parametro
CREATE FUNCTION ej3 (@fecha date)
RETURNS TABLE 
AS
RETURN 
(

	SELECT * from hospedaje where @fecha=fecha_ingreso
)
GO
select *from ej3 ('2018-10-05')
