import tkinter as tk
from client.gui_app import Frame , barra_menu
def main():
    root = tk.Tk()
    root.title('CATALOGO DE PELICULAS') ##titulo
    ##root.iconbitmap('img/cp-logo.ico')
    root.resizable(0,0)  ## opcion de modificar tamaño()
    barra_menu(root)
    app = Frame(root = root)

    app.mainloop()
    
    root.mainloop()

if __name__ == '__main__':
    main()




