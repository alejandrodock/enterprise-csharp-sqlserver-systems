from .conexion_db import ConexionDB
from tkinter import messagebox

def crear_tabla():
    conexion = ConexionDB()

    sql = '''
    CREATE TABLE peliculas(
    
        id_pelicula INTEGER,
        nombre VARCHAR(100),
        duracion VARCHAR(10),
        genero VARCHAR(100),
        color VARCHAR(100),
        
        PRIMARY KEY(id_pelicula AUTOINCREMENT)

    )'''

    try:
        conexion.cursor.execute(sql)
        conexion.cerrar()
        titulo = 'crear registro'
        mensaje = 'se creo la tabla en la base de datos'
        messagebox.showinfo(titulo , mensaje)
    except: 
        titulo = 'crear registro'
        mensaje = ' la tabla ya esta creada'
        messagebox.showinfo(titulo , mensaje)

def borrar_tabla():
    conexion = ConexionDB()
    sql = 'DROP TABLE peliculas'

    try:
        conexion.cursor.execute(sql)
        conexion.cerrar()
        titulo = 'BORRAR REGISTRO'
        mensaje = 'la tabla  se BORRO de la base de datos con exito' 
        messagebox.showinfo(titulo , mensaje)
    except:
        titulo = 'BORRAR registro'
        mensaje = 'NO HAY TABLA PARA BORRAR'
        messagebox.showerror(titulo , mensaje)


class Pelicula:
    def __init__(self, nombre, duracion, genero, color):
        self.id_pelicula = None
        self.nombre = nombre
        self.duracion = duracion
        self.genero = genero
        self.color = color  # Nuevo campo color

    def __str__(self):
        return f'Pelicula[{self.nombre}, {self.duracion}, {self.genero}, {self.color}]'


def guardar(pelicula):
    conexion = ConexionDB()

    sql = f"""INSERT INTO peliculas (nombre, duracion, genero, color) 
    VALUES('{pelicula.nombre}', '{pelicula.duracion}', '{pelicula.genero}', '{pelicula.color}')"""

    try:
        conexion.cursor.execute(sql)
        conexion.cerrar()
    except:
        titulo = 'Conexión al registro'
        mensaje = 'La tabla "peliculas" no está creada en la base de datos'
        messagebox.showinfo(titulo, mensaje)



def listar():
    conexion = ConexionDB()

    lista_peliculas = []
    sql = "SELECT * FROM peliculas"
    

    try:
        conexion.cursor.execute(sql)    
        lista_peliculas = conexion.cursor.fetchall()
        conexion.cerrar()
    except:
        titulo = 'CONEXION AL REGISTRO'
        mensaje = 'CREA LA TABLA EN LA BASE DE DATOS' 
        messagebox.showwarning(titulo , mensaje)

    return lista_peliculas


def editar(pelicula, id_pelicula):
    conexion = ConexionDB()

    sql = f"""UPDATE peliculas
    SET nombre = '{pelicula.nombre}', 
    duracion = '{pelicula.duracion}',
    genero = '{pelicula.genero}',
    color = '{pelicula.color}'
    WHERE id_pelicula = {id_pelicula}"""

    try:
        conexion.cursor.execute(sql)
        conexion.cerrar()
    except:
        titulo = 'EDICION DE DATOS'
        mensaje = ' no se pudo editar este registro'
        messagebox.showerror(titulo,mensaje)

def eliminar(id_pelicula):
    conexion = ConexionDB()
    sql = f'DELETE FROM peliculas WHERE id_pelicula = {id_pelicula}'
    try:
        conexion.cursor.execute(sql)
        conexion.cerrar()
    except:
        titulo = 'ELIMINAR DATOS'
        mensaje = ' no se pudo ELIMINAR este registro'
        messagebox.showerror(titulo,mensaje)


