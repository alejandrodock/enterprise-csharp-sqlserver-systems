use aloja
--realizar un procedimiento para mostrar todos los hoteles  
CREATE PROCEDURE  hoteles
AS
BEGIN
select* from HOTEL
END
GO
execute hoteles
--crear un procedimiento almacenado para insertar un totel en la tabla hoteles
CREATE PROCEDURE  addhotel
   @id_hotel int,
    @nombre VARCHAR(255),
    @direccion VARCHAR(100)
AS
BEGIN
insert into HOTEL values (@id_hotel,@nombre,@direccion)
SELECT*FROM HOTEL
END
GO
execute addhotel @id_hotel=333,@nombre='AA',@direccion='VV'

-- 1.-Crear un procedimiento almacenado para eliminar un hotel por ID

CREATE PROCEDURE EliminarHotel
    @id_hotel INT
AS
BEGIN
   
    DELETE FROM HOTEL
    WHERE id_hotel = @id_hotel;
	SELECT*FROM HOTEL
END

EXECute EliminarHotel  333;

--2 crear un procedimuento para actualizar la tabla huesped en el refistro carlos por carlitos

CREATE PROCEDURE ActualizarHuesped
    @ci INT,
    @nombre_huesped VARCHAR(25),
    @ap_paterno VARCHAR(15),
    @ap_materno VARCHAR(15),
    @nacionalidad VARCHAR(15)
AS
BEGIN

    UPDATE HUESPED
    SET nombre_huesped = @nombre_huesped,
        ap_paterno = @ap_paterno,
        ap_materno = @ap_materno,
        nacionalidad = @nacionalidad
    WHERE ci = @ci;
SELECT*FROM HUESPED
END

EXEC ActualizarHuesped 11, @nombre_huesped = 'WQ', @ap_paterno = 'cARRILLO', @ap_materno = 'cHACHAQUI', @nacionalidad = 'PERUANA';

--3.- crear unprocedimiento para eliminar un registro de hospedaje mediante el cod_hospedaje
CREATE PROCEDURE EliminarHospedaje
    @cod_hospedaje INT
AS
BEGIN

    DELETE FROM HOSPEDAJE
    WHERE cod_hospedaje = @cod_hospedaje;
SELECT*FROM HOSPEDAJE
END
EXEC EliminarHospedaje 3;
--3.1.- crear unprocedimiento para eliminar un registro de hospedaje mediante la fecha_ingreso
CREATE PROCEDURE EliminarHospedajePorFecha
    @fecha_ingreso date
AS
BEGIN
    -- Realizar la eliminaci�n en la tabla HOSPEDAJE
    DELETE FROM HOSPEDAJE
    WHERE fecha_ingreso = @fecha_ingreso;PHP
    SELECT * FROM HOSPEDAJE;
END

-- Ejecutar el procedimiento almacenado
EXEC EliminarHospedajePorFecha @fecha_ingreso = '2018-10-10';


--4.- crear un procedimiento almacenado para actualizar la tabla habitacion actualizar el numero de camas segun num_camas
CREATE PROCEDURE ActualizarNumeroCamasHabitacion
    @num_habitacion INT,
    @nuevo_num_camas INT
AS
BEGIN
    UPDATE HABITACION
    SET num_camas = @nuevo_num_camas
    WHERE num_habitacion = @num_habitacion;
	select *from HABITACION
END

EXEC ActualizarNumeroCamasHabitacion  100, @nuevo_num_camas = 3;

--para eliminar procedimientos 
DROP PROCEDURE IF EXISTS ActualizarHuesped;

select *from HOSPEDAJE
--realizar . para eliminar una habitacion mediante el  num habitacion


-- Crear un procedimiento almacenado para eliminar una habitaci�n y su referencia en el hotel por num_habitacion
CREATE PROCEDURE EliminarHabitacionYReferenciaEnHotel
    @num_habitacion INT
AS
BEGIN
    -- Comprobar si la habitaci�n existe
    IF EXISTS (SELECT * FROM HABITACION WHERE num_habitacion = @num_habitacion)
    BEGIN
        -- Iniciar una transacci�n
        BEGIN TRANSACTION;

        UPDATE HOTEL
        SET id_hotel = NULL
        WHERE id_hotel = @num_habitacion;

        DELETE FROM HABITACION
        WHERE num_habitacion = @num_habitacion;

        COMMIT;
    END
    ELSE
    BEGIN
       THROW 50000, 'La habitaci�n no existe.', 1;
    END
END
SELECT *FROM HABITACION





-- Crear un procedimiento almacenado para insertar en la tabla HOSPEDAJE con mensajes de error espec�ficos
CREATE PROCEDURE InsertarHospedaje
    @cod_hospedaje int,
    @ci int,
    @num_habitacion int,
    @id_hotel int,
    @fecha_ingreso date,
    @fecha_salida date
AS
BEGIN
    DECLARE @error_message NVARCHAR(1000);

    IF NOT EXISTS (SELECT 1 FROM HUESPED WHERE ci = @ci)
    BEGIN
        SET @error_message = 'No se pudo insertar: Clave for�nea "ci" inexistente.';
    END
    IF NOT EXISTS (SELECT 1 FROM HABITACION WHERE num_habitacion = @num_habitacion)
    BEGIN
        SET @error_message = 'No se pudo insertar: Clave for�nea "num_habitacion" inexistente.';
    END
    IF NOT EXISTS (SELECT 1 FROM HOTEL WHERE id_hotel = @id_hotel)
    BEGIN
        SET @error_message = 'No se pudo insertar: Clave for�nea "id_hotel" inexistente.';
    END

    IF @error_message IS NOT NULL
    BEGIN
        THROW 50000, @error_message, 1;
    END
    INSERT INTO HOSPEDAJE (cod_hospedaje, ci, num_habitacion, id_hotel, fecha_ingreso, fecha_salida)
    VALUES (@cod_hospedaje, @ci, @num_habitacion, @id_hotel, @fecha_ingreso, @fecha_salida);
  
    PRINT 'Hospedaje insertado correctamente.';
END

select * from HABITACION
SELECT * FROM HOTEL 
SELECT * FROM HOSPEDAJE
SELECT * FROM HUESPED
EXEC InsertarHospedaje
    @cod_hospedaje = 1,
    @ci = 123,  -- Debe existir en la tabla HUESPED
    @num_habitacion = 100,  -- Debe existir en la tabla HABITACION
    @id_hotel = 111,  -- Debe existir en la tabla HOTEL
    @fecha_ingreso = '2023-10-30',
    @fecha_salida = '2023-11-05';

