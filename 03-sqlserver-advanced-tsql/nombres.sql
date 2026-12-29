use laboratorio 
create table Personas(
ci numeric  not null,
telefono numeric null,
ap_paterno  varchar (21) null,
ap_materno varchar (21) not null,
nombre varchar (30) null,
genero varchar (2) not null,
correo varchar (30),
)
go

-- Insertamos datos a la tabla Personas
-- para tal caso usamos la instruccion insert


insert into Personas values(10000001,70000001,'Cutili','Bernabe','Alejandro','M','sample.user@example.com')


insert into Personas values(10000001,70000001,'Cutili','Bernabe','Aleandro','M','sample.user@example.com')


insert into Personas values(10000001,70000001,'Cutili','Bernabe','roberto','M','sample.contact@example.com')


insert into Personas values(10000001,70000001,'Mendoza','Vedia','camila','M','sample.contact@example.com')


insert into Personas values(10000001,70000001,'Vedia','Mamani','llucas','M','sample.contact@example.com')


insert into Personas values(10000001,70000001,'Arion','Carrillo','jose','M','sample.contact@example.com')

insert into Personas values(10000001,70000001,'Mamani','Mamani','Isabela','M','sample.contact@example.com')
insert into Personas values(10000001,70000001,'Cutipa','Manzaneda','Fernando','M','sample.contact@example.com')
insert into Personas values(10000001,70000001,'Alanoca','Tito','Nayda','M','sample.contact@example.com')
insert into Personas values(10000001,70000001,'Hernandez','Mamani','Yorch','M','sample.contact@example.com')
insert into Personas values(10000001,70000001,'Guzman','Mita','Mar','M','sample.contact@example.com')
insert into Personas values(10000001,70000001,'Gutierrez','Mendez','Mauro','M','sample.contact@example.com')
insert into Personas values(10000001,70000001,'Quispe','Mamani','Tiago','M','sample.contact@example.com')

-- verificamos si inserto los datos

select * from Personas
 

