create database ESCUELA


USE ESCUELA
GO

create table Estudiante
(
codEstudiante char(10)primary key not null,
Nom varchar(50) not null,
Ape varchar(50) ,
IdPadre char(10)
)
go
create table Curso(
codCurso char(10)primary key not null,
nomCurso varchar(50) not null,
)
go
create proc registrarEstudiante(
@CodEstudiante char(10),
@Nom varchar(50),
@Ape varchar(50),
@IdApoderado char(10)
)
as
begin
insert into Estudiante values(@codEstudiante,@Nom,@Ape,@IdApoderado)

end
go


SELECT * FROM ESTUDIANTE

create proc editarEstudiante(
@CodEstudiante char(10),
@Nom varchar(50),
@Ape varchar(50),
@idapoderado char(10)
)
as
begin
update Estudiante set codEstudiante=@CodEstudiante,Nom=@Nom,Ape=@Ape,IdPadre=@idapoderado
where codEstudiante=@CodEstudiante
end
go
/////////////////////////////////////////////
create proc mostrarEstudiante
as
select * from Estudiante 
go
//////////////////////////////////
create proc eliminarEstudiante
(
@codEstudiante char(10)
)
as 
delete from Estudiante
where codEstudiante=@codEstudiante
go

///////////////////////////
create table Apoderado
(
IdPadre char(10)primary key not null,
Nombre varchar(50)not null,
Apellido varchar(50)not null,
Telefono varchar(50),
)


/*PROCEDIMIENTOS PARA EL APODERADO*/
create proc RegistrarApoderado(
@Id_Apoderado char(10),
@Nombre varchar(50),
@Apellido varchar(50),
@Telefono varchar(50)
)
as
begin
insert into Apoderado values(@Id_Apoderado,@Nombre,@Apellido,@Telefono)
end
go


create proc eliminarApoderado
(
@IdApoderado char(10)
)
as 
delete from Apoderado
where IdPadre=@IdApoderado
go


create proc mostrarApoderado
as
select * from Apoderado 
go
SELECT * FROM Estudiante
go

create proc editarApoderado(
@Idapoderado char(10),
@Nom varchar(50),
@Ape varchar(50),
@tel varchar(50)
)
as
begin
update Apoderado set IdPadre=@Idapoderado,Nombre=@Nom,Apellido=@Ape,Telefono=@tel
where IdPadre=@Idapoderado
end
go

--Procedidmientos de la tabla curso

create proc registrarCurso(
@codCurso char(10),
@nomCUrso varchar(50)
)
as
begin
insert into Curso values(@codCurso,@nomCurso)
end
go


SELECT * FROM Curso
go
create proc editarCurso(
@codCurso char(10),
@nomCurso varchar(50)
)
as
begin
update Curso set codCurso=@codCurso,nomCurso=@nomCurso
where codCurso=@codCurso
end
go

create proc mostrarCurso
as
select * from Curso 
go

create proc eliminarCurso
(
@codCurso char(10)
)
as 

delete from Curso
where codCurso=@codCurso
go
--Procedimientos para la tabla Matriculacion
create table Matriculacion
(
Cod_Inscripcion char(10)primary key not null,
cod_cur char(10) not null,
cod_est char(10)not null,
tipo varchar(50)not null,
gestion varchar(50),
fecha date
)
/*.AddWithValue("@cod_cur", dts.codigoCur)
                .AddWithValue("@cod_est", dts.codigoEst)
                .AddWithValue("@tipo", dts.tipoMatri)
                .AddWithValue("@gestion", dts.gest)
                .AddWithValue("@fecha", dts.fech)*/

go
create proc RegistrarMatricula(
@cod_Inscripcion char(10),
@cod_cur char(10),
@cod_est char(10),
@tipo varchar(50),
@gestion varchar(50),
@fecha date
)
as
begin
insert into Matriculacion values(@cod_Inscripcion,@cod_cur,
				@cod_est,@tipo,@gestion,@fecha)
end
go

create proc eliminarMatricula
(
@cod_Inscripcion char(10)
)
as 
delete from Matriculacion
where Cod_Inscripcion=@cod_Inscripcion
go


create proc mostrarMatricula
as
select * from Matriculacion 
go

create proc editarMatriculacion(
@cod_Inscripcion char(10),
@cod_cur char(10),
@cod_est char(10),
@tipo varchar(50),
@gestion varchar(50),
@fecha date
)
as
begin
update Matriculacion set cod_cur=@cod_cur,cod_est=@cod_est,
tipo=@tipo,gestion=@gestion
where Cod_Inscripcion=@cod_Inscripcion
end
go
