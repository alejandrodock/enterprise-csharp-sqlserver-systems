create database Ingreso1

use Ingreso1
go

create table Usuario
(cod_usuario varchar(5) not null,
nombre varchar(35) not null,
password_usuario varchar(12),
primary key(cod_usuario)
);
select * from Usuario

----------------------------------------------------------
--PROCEDIMIENTOS ALMACENADOS
 create procedure mostrar_usuarios
 as
 select * from usuario order by  cod_usuario
 go
 ----------------------------------------------------------
 create procedure insertar_usuario
 @cod_usuario varchar(5),
 @nombre varchar(35),
 @password_usuario varchar(12)
 as
 insert into usuario (cod_usuario,nombre,password_usuario)
 values(@cod_usuario,@nombre,@password_usuario)
 go

 exec insertar_usuario 'U001','IVAN','SIL500'
 select * from usuario
 ----------------------------------------------------------------------------
  create procedure validar_usuario 
 @nombre varchar(35),
 @password_usuario varchar(12)
 as
 select * from usuario
 where nombre =@nombre and password_usuario =@password_usuario 
 go
 


 create procedure verifica_usuario
  @cod_usuario varchar(5)
  as
  Select * from usuario 
where cod_usuario  =@cod_usuario 

select * from usuario
exec verifica_usuario u001
---------------------------------------------------------------------------------
create procedure edita_usuarios
 @cod_usuario varchar(5),
 @nombres varchar(35),
 @password_usuario varchar(12) 
 as
 update usuario set nombre=@nombres,password_usuario=@password_usuario
 where cod_usuario=@cod_usuario
 go
 --------------------------------------------------------------------------------------------------------------------
 create procedure elimina_usuarios
 @cod_usuario varchar(5)
 as
 delete from usuario 
 where cod_usuario=@cod_usuario
 go
 ------------------------------------
 create procedure verifica_password_acceso
 @password_acceso varchar (12)
 as
 Select * from usuario
 where password_usuario =@password_acceso 
 go
 select  * from usuario
