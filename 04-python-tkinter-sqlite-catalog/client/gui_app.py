import tkinter as tk
from tkinter import ttk
from tkinter import messagebox
from model.pelicula_dao import crear_tabla, borrar_tabla
from model.pelicula_dao import Pelicula, guardar, listar, editar, eliminar


def barra_menu(root):
    barra_menu = tk.Menu(root)
    root.config(menu=barra_menu, width=300, height=300)

    menu_inicio = tk.Menu(barra_menu, tearoff=0)
    barra_menu.add_cascade(label='Inicio', menu=menu_inicio)

    menu_inicio.add_command(label='Crear un registro en DB', command=crear_tabla)
    menu_inicio.add_command(label='Eliminar registro en DB', command=borrar_tabla)
    menu_inicio.add_command(label='Salir', command=root.destroy)


class Frame(tk.Frame):
    def __init__(self, root=None):
        super().__init__(root, width=480, height=320)
        self.root = root
        self.pack()
        self.id_pelicula = None

        self.campos_pelicula()
        self.deshabilitar_campos()
        self.tabla_peliculas()

    def campos_pelicula(self):
        self.label_nombre = tk.Label(self, text='Nombre: ')
        self.label_nombre.config(font=('Arial', 12, 'bold'))
        self.label_nombre.grid(row=0, column=0, padx=10, pady=10)

        self.label_duracion = tk.Label(self, text='Duración: ')
        self.label_duracion.config(font=('Arial', 12, 'bold'))
        self.label_duracion.grid(row=1, column=0, padx=10, pady=10)

        self.label_genero = tk.Label(self, text='Género: ')
        self.label_genero.config(font=('Arial', 12, 'bold'))
        self.label_genero.grid(row=2, column=0, padx=10, pady=10)

        self.label_color = tk.Label(self, text='Color: ')
        self.label_color.config(font=('Arial', 12, 'bold'))
        self.label_color.grid(row=3, column=0, padx=10, pady=10)

        self.mi_nombre = tk.StringVar()
        self.entry_nombre = tk.Entry(self, textvariable=self.mi_nombre)
        self.entry_nombre.config(width=50, font=('Arial', 12, 'bold'))
        self.entry_nombre.grid(row=0, column=1, padx=10, pady=10)

        self.mi_duracion = tk.StringVar()
        self.entry_duracion = tk.Entry(self, textvariable=self.mi_duracion)
        self.entry_duracion.config(width=50, font=('Arial', 12, 'bold'))
        self.entry_duracion.grid(row=1, column=1, padx=10, pady=10)

        self.mi_genero = tk.StringVar()
        self.entry_genero = tk.Entry(self, textvariable=self.mi_genero)
        self.entry_genero.config(width=50, font=('Arial', 12, 'bold'))
        self.entry_genero.grid(row=2, column=1, padx=10, pady=10)

        self.mi_color = tk.StringVar()
        self.entry_color = tk.Entry(self, textvariable=self.mi_color)
        self.entry_color.config(width=50, font=('Arial', 12, 'bold'))
        self.entry_color.grid(row=3, column=1, padx=10, pady=10)

        self.btn_nuevo = tk.Button(self, text="NUEVO", command=self.habilitar_campos)
        self.btn_nuevo.config(width=20, font=('Arial', 12, 'bold'), fg='#158456',
                              bg='#DAD5D6', cursor='hand2', activebackground='#35BD6F')
        self.btn_nuevo.grid(row=4, column=0, padx=10, pady=10, columnspan=2)

        self.btn_guardar = tk.Button(self, text="GUARDAR", command=self.guardar_datos)
        self.btn_guardar.config(width=20, font=('Arial', 12, 'bold'), fg='#158456',
                               bg='#1658A2', cursor='hand2', activebackground='#3586DF')
        self.btn_guardar.grid(row=4, column=1, padx=10, pady=10, columnspan=2)

        self.btn_cancelar = tk.Button(self, text="CANCELAR", command=self.deshabilitar_campos)
        self.btn_cancelar.config(width=20, font=('Arial', 12, 'bold'), fg='#158456',
                                 bg='#E15370', cursor='hand2', activebackground='#E15370')
        self.btn_cancelar.grid(row=4, column=2, padx=10, pady=10, columnspan=2)

    def habilitar_campos(self):
        self.mi_nombre.set('')
        self.mi_duracion.set('')
        self.mi_genero.set('')
        self.mi_color.set('')

        self.entry_nombre.config(state='normal')
        self.entry_duracion.config(state='normal')
        self.entry_genero.config(state='normal')
        self.entry_color.config(state='normal')

        self.btn_guardar.config(state='normal')
        self.btn_cancelar.config(state='normal')

    def deshabilitar_campos(self):
        self.mi_nombre.set('')
        self.mi_duracion.set('')
        self.mi_genero.set('')
        self.mi_color.set('')

        self.entry_nombre.config(state='disabled')
        self.entry_duracion.config(state='disabled')
        self.entry_genero.config(state='disabled')
        self.entry_color.config(state='disabled')

        self.btn_guardar.config(state='disabled')
        self.btn_cancelar.config(state='disabled')

    def guardar_datos(self):
        pelicula = Pelicula(
            self.mi_nombre.get(),
            self.mi_duracion.get(),
            self.mi_genero.get(),
            self.mi_color.get()
        )

        if self.id_pelicula is None:
            guardar(pelicula)
        else:
            editar(pelicula, self.id_pelicula)

        self.tabla_peliculas()

        # DESHABILITA CAMPOS
        self.deshabilitar_campos()

    def tabla_peliculas(self):
        self.lista_peliculas = listar()
        self.lista_peliculas.reverse()

        self.tabla = ttk.Treeview(self, column=('Nombre', 'Duracion', 'Genero', 'Color'))
        self.tabla.grid(row=5, column=0, columnspan=5, sticky='nse')

        # SCROLLBAR
        self.scroll = ttk.Scrollbar(self, orient='vertical', command=self.tabla.yview)
        self.scroll.grid(row=5, column=5, sticky='nse')
        self.tabla.configure(yscrollcommand=self.scroll.set)

        self.tabla.heading('#0', text='ID')
        self.tabla.heading('#1', text='NOMBRE')
        self.tabla.heading('#2', text='DURACION')
        self.tabla.heading('#3', text='GENERO')
        self.tabla.heading('#4', text='COLOR')

        for p in self.lista_peliculas:
            self.tabla.insert('', 0, text=p[0], values=(p[1], p[2], p[3],p[4]))

        # BOTON EDITAR
        self.btn_editar = tk.Button(self, text="EDITAR", command=self.editar_datos)
        self.btn_editar.config(width=20, font=('Arial', 12, 'bold'), fg='#158456',
                               bg='#DAD5D6', cursor='hand2', activebackground='#35BD6F')
        self.btn_editar.grid(row=6, column=0, padx=10, pady=10, columnspan=2)

        # BOTON ELIMINAR
        self.btn_eliminar = tk.Button(self, text="ELIMINAR", command=self.eliminar_datos)
        self.btn_eliminar.config(width=20, font=('Arial', 12, 'bold'), fg='#E15370',
                                 bg='#E15370', cursor='hand2', activebackground='#E15370')
        self.btn_eliminar.grid(row=6, column=2, padx=10, pady=10, columnspan=2)

    def editar_datos(self):
        try:
            self.id_pelicula = self.tabla.item(self.tabla.selection())['text']
            self.nombre_pelicula = self.tabla.item(self.tabla.selection())['values'][0]
            self.duracion_pelicula = self.tabla.item(self.tabla.selection())['values'][1]
            self.genero_pelicula = self.tabla.item(self.tabla.selection())['values'][2]
            self.color_pelicula = self.tabla.item(self.tabla.selection())['values'][3]

            self.habilitar_campos()

            self.entry_nombre.insert(0, self.nombre_pelicula)
            self.entry_duracion.insert(0, self.duracion_pelicula)
            self.entry_genero.insert(0, self.genero_pelicula)
            self.entry_color.insert(0, self.color_pelicula)

        except:
            pass

    def eliminar_datos(self):
        try:
            self.id_pelicula = self.tabla.item(self.tabla.selection())['text']
            eliminar(self.id_pelicula)

            self.tabla_peliculas()

        except:
            titulo = 'ELIMINAR DE DATOS'
            mensaje = ' no SELECCIONO NINGUN registro'
            messagebox.showerror(titulo, mensaje)


root = tk.Tk()
app = Frame(root)
barra_menu(root)
root.mainloop()

