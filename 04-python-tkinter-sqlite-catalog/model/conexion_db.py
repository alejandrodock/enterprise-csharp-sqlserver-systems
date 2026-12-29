import sqlite3
import os

class ConexionDB:
  def __init__(self):
      self.base_datos = 'database\peliculas.db'
      # Crear la carpeta si no existe
      if not os.path.exists(os.path.dirname(self.base_datos)):
          os.makedirs(os.path.dirname(self.base_datos))
      self.conexion = sqlite3.connect(self.base_datos)
      self.cursor = self.conexion.cursor()

  def cerrar(self):
      self.conexion.commit()
      self.conexion.close()


