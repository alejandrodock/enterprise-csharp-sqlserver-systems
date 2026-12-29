<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FRM_Usuario
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        btnEditar = New Button()
        btnGuardar = New Button()
        lbl_cod = New Label()
        lbl_pass_usuario = New Label()
        txtPasswordU = New TextBox()
        lbl_nombre = New Label()
        txtNombre = New TextBox()
        txtCodigo = New TextBox()
        btnNuevo = New Button()
        GroupBox1 = New GroupBox()
        btnSalir = New Button()
        inexistente = New Label()
        btnEliminar = New Button()
        datalistado = New DataGridView()
        Eliminar = New DataGridViewCheckBoxColumn()
        cbEliminar = New CheckBox()
        btnBuscar = New Button()
        txtBuscar = New TextBox()
        cbocampo = New ComboBox()
        error_icono = New ErrorProvider(components)
        dlg = New OpenFileDialog()
        GroupBox1.SuspendLayout()
        CType(datalistado, ComponentModel.ISupportInitialize).BeginInit()
        CType(error_icono, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnEditar
        ' 
        btnEditar.Location = New Point(162, 287)
        btnEditar.Name = "btnEditar"
        btnEditar.Size = New Size(93, 48)
        btnEditar.TabIndex = 14
        btnEditar.Text = "EDITAR"
        btnEditar.UseVisualStyleBackColor = True
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Location = New Point(296, 287)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(103, 48)
        btnGuardar.TabIndex = 13
        btnGuardar.Text = "GUARDAR"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' lbl_cod
        ' 
        lbl_cod.AutoSize = True
        lbl_cod.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_cod.Location = New Point(71, 96)
        lbl_cod.Name = "lbl_cod"
        lbl_cod.Size = New Size(197, 25)
        lbl_cod.TabIndex = 12
        lbl_cod.Text = "CODIGO DE USUARIO"
        ' 
        ' lbl_pass_usuario
        ' 
        lbl_pass_usuario.AutoSize = True
        lbl_pass_usuario.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_pass_usuario.Location = New Point(74, 217)
        lbl_pass_usuario.Name = "lbl_pass_usuario"
        lbl_pass_usuario.Size = New Size(112, 25)
        lbl_pass_usuario.TabIndex = 11
        lbl_pass_usuario.Text = "PASSWORD"
        ' 
        ' txtPasswordU
        ' 
        txtPasswordU.Location = New Point(274, 215)
        txtPasswordU.Name = "txtPasswordU"
        txtPasswordU.Size = New Size(125, 27)
        txtPasswordU.TabIndex = 10
        ' 
        ' lbl_nombre
        ' 
        lbl_nombre.AutoSize = True
        lbl_nombre.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_nombre.Location = New Point(74, 159)
        lbl_nombre.Name = "lbl_nombre"
        lbl_nombre.Size = New Size(91, 25)
        lbl_nombre.TabIndex = 9
        lbl_nombre.Text = "NOMBRE"
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(274, 158)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(125, 27)
        txtNombre.TabIndex = 8
        ' 
        ' txtCodigo
        ' 
        txtCodigo.Location = New Point(274, 97)
        txtCodigo.Name = "txtCodigo"
        txtCodigo.Size = New Size(125, 27)
        txtCodigo.TabIndex = 15
        ' 
        ' btnNuevo
        ' 
        btnNuevo.Location = New Point(45, 287)
        btnNuevo.Name = "btnNuevo"
        btnNuevo.Size = New Size(93, 48)
        btnNuevo.TabIndex = 16
        btnNuevo.Text = "NUEVO"
        btnNuevo.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnSalir)
        GroupBox1.Controls.Add(inexistente)
        GroupBox1.Controls.Add(btnEliminar)
        GroupBox1.Controls.Add(datalistado)
        GroupBox1.Controls.Add(cbEliminar)
        GroupBox1.Controls.Add(btnBuscar)
        GroupBox1.Controls.Add(txtBuscar)
        GroupBox1.Controls.Add(cbocampo)
        GroupBox1.Location = New Point(461, 93)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(960, 573)
        GroupBox1.TabIndex = 17
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' btnSalir
        ' 
        btnSalir.Location = New Point(525, 438)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(103, 48)
        btnSalir.TabIndex = 18
        btnSalir.Text = "SALIR"
        btnSalir.UseVisualStyleBackColor = True
        ' 
        ' inexistente
        ' 
        inexistente.AutoSize = True
        inexistente.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        inexistente.Location = New Point(473, 227)
        inexistente.Name = "inexistente"
        inexistente.Size = New Size(0, 25)
        inexistente.TabIndex = 20
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(367, 438)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(93, 48)
        btnEliminar.TabIndex = 19
        btnEliminar.Text = "ELIMINAR"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' datalistado
        ' 
        datalistado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        datalistado.Columns.AddRange(New DataGridViewColumn() {Eliminar})
        datalistado.Location = New Point(59, 209)
        datalistado.Name = "datalistado"
        datalistado.RowHeadersWidth = 51
        datalistado.Size = New Size(847, 303)
        datalistado.TabIndex = 20
        ' 
        ' Eliminar
        ' 
        Eliminar.HeaderText = "Eliminar"
        Eliminar.MinimumWidth = 6
        Eliminar.Name = "Eliminar"
        Eliminar.Resizable = DataGridViewTriState.True
        Eliminar.SortMode = DataGridViewColumnSortMode.Automatic
        Eliminar.Width = 125
        ' 
        ' cbEliminar
        ' 
        cbEliminar.AutoSize = True
        cbEliminar.Location = New Point(59, 139)
        cbEliminar.Name = "cbEliminar"
        cbEliminar.Size = New Size(97, 24)
        cbEliminar.TabIndex = 19
        cbEliminar.Text = "ELIMINAR"
        cbEliminar.UseVisualStyleBackColor = True
        ' 
        ' btnBuscar
        ' 
        btnBuscar.Location = New Point(449, 54)
        btnBuscar.Name = "btnBuscar"
        btnBuscar.Size = New Size(93, 48)
        btnBuscar.TabIndex = 18
        btnBuscar.Text = "BUSCAR"
        btnBuscar.UseVisualStyleBackColor = True
        ' 
        ' txtBuscar
        ' 
        txtBuscar.Location = New Point(262, 64)
        txtBuscar.Name = "txtBuscar"
        txtBuscar.Size = New Size(125, 27)
        txtBuscar.TabIndex = 1
        ' 
        ' cbocampo
        ' 
        cbocampo.FormattingEnabled = True
        cbocampo.Items.AddRange(New Object() {"Codigo", "Nombre"})
        cbocampo.Location = New Point(59, 64)
        cbocampo.Name = "cbocampo"
        cbocampo.Size = New Size(151, 28)
        cbocampo.TabIndex = 0
        ' 
        ' error_icono
        ' 
        error_icono.ContainerControl = Me
        ' 
        ' dlg
        ' 
        dlg.FileName = "OpenFileDialog1"
        ' 
        ' FRM_Usuario
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1508, 697)
        Controls.Add(GroupBox1)
        Controls.Add(btnNuevo)
        Controls.Add(txtCodigo)
        Controls.Add(btnEditar)
        Controls.Add(btnGuardar)
        Controls.Add(lbl_cod)
        Controls.Add(lbl_pass_usuario)
        Controls.Add(txtPasswordU)
        Controls.Add(lbl_nombre)
        Controls.Add(txtNombre)
        Name = "FRM_Usuario"
        Text = "Form_Ususario"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(datalistado, ComponentModel.ISupportInitialize).EndInit()
        CType(error_icono, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnEditar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents lbl_cod As Label
    Friend WithEvents lbl_pass_usuario As Label
    Friend WithEvents txtPasswordU As TextBox
    Friend WithEvents lbl_nombre As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents btnNuevo As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbEliminar As CheckBox
    Friend WithEvents btnBuscar As Button
    Friend WithEvents txtBuscar As TextBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents datalistado As DataGridView
    Friend WithEvents Eliminar As DataGridViewCheckBoxColumn
    Friend WithEvents error_icono As ErrorProvider
    Friend WithEvents dlg As OpenFileDialog
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnSalir As Button
    Friend WithEvents inexistente As Label
End Class

