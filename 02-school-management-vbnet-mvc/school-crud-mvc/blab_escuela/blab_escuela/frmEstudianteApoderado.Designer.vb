<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEstudianteApoderado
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
        GroupBox1 = New GroupBox()
        btnSalir = New Button()
        btnEliminarApo = New Button()
        btnEditar = New Button()
        btnRegistarApo = New Button()
        txtTelefono = New TextBox()
        Label5 = New Label()
        txtApellido = New TextBox()
        txtNombre = New TextBox()
        txtIdApo = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        inexistente = New Label()
        txtFlag = New TextBox()
        rbtEliminar = New CheckBox()
        txtbuscar = New TextBox()
        cbocampo = New ComboBox()
        DataListado = New DataGridView()
        Eliminar = New DataGridViewTextBoxColumn()
        GroupBox1.SuspendLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnSalir)
        GroupBox1.Controls.Add(btnEliminarApo)
        GroupBox1.Controls.Add(btnEditar)
        GroupBox1.Controls.Add(btnRegistarApo)
        GroupBox1.Controls.Add(txtTelefono)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(txtApellido)
        GroupBox1.Controls.Add(txtNombre)
        GroupBox1.Controls.Add(txtIdApo)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Location = New Point(35, 44)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(411, 371)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "APODERADO"
        ' 
        ' btnSalir
        ' 
        btnSalir.Location = New Point(238, 323)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(94, 29)
        btnSalir.TabIndex = 17
        btnSalir.Text = "CERRAR"
        btnSalir.UseVisualStyleBackColor = True
        ' 
        ' btnEliminarApo
        ' 
        btnEliminarApo.Location = New Point(85, 323)
        btnEliminarApo.Name = "btnEliminarApo"
        btnEliminarApo.Size = New Size(94, 29)
        btnEliminarApo.TabIndex = 16
        btnEliminarApo.Text = "ELIMINAR"
        btnEliminarApo.UseVisualStyleBackColor = True
        ' 
        ' btnEditar
        ' 
        btnEditar.Location = New Point(238, 256)
        btnEditar.Name = "btnEditar"
        btnEditar.Size = New Size(94, 29)
        btnEditar.TabIndex = 15
        btnEditar.Text = "EDITAR"
        btnEditar.UseVisualStyleBackColor = True
        ' 
        ' btnRegistarApo
        ' 
        btnRegistarApo.Location = New Point(85, 256)
        btnRegistarApo.Name = "btnRegistarApo"
        btnRegistarApo.Size = New Size(94, 29)
        btnRegistarApo.TabIndex = 14
        btnRegistarApo.Text = "REGISTRAR"
        btnRegistarApo.UseVisualStyleBackColor = True
        ' 
        ' txtTelefono
        ' 
        txtTelefono.Location = New Point(207, 193)
        txtTelefono.Name = "txtTelefono"
        txtTelefono.Size = New Size(125, 27)
        txtTelefono.TabIndex = 13
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(45, 193)
        Label5.Name = "Label5"
        Label5.Size = New Size(65, 20)
        Label5.TabIndex = 12
        Label5.Text = "telefono"
        ' 
        ' txtApellido
        ' 
        txtApellido.Location = New Point(207, 149)
        txtApellido.Name = "txtApellido"
        txtApellido.Size = New Size(125, 27)
        txtApellido.TabIndex = 11
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(207, 107)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(125, 27)
        txtNombre.TabIndex = 10
        ' 
        ' txtIdApo
        ' 
        txtIdApo.Location = New Point(207, 62)
        txtIdApo.Name = "txtIdApo"
        txtIdApo.Size = New Size(125, 27)
        txtIdApo.TabIndex = 9
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(45, 149)
        Label4.Name = "Label4"
        Label4.Size = New Size(75, 20)
        Label4.TabIndex = 8
        Label4.Text = "APELLIDO"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(45, 107)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 20)
        Label3.TabIndex = 7
        Label3.Text = "NOMBRE"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(45, 62)
        Label2.Name = "Label2"
        Label2.Size = New Size(117, 20)
        Label2.TabIndex = 6
        Label2.Text = "ID APODERADO"
        ' 
        ' inexistente
        ' 
        inexistente.AutoSize = True
        inexistente.Location = New Point(730, 472)
        inexistente.Name = "inexistente"
        inexistente.Size = New Size(82, 20)
        inexistente.TabIndex = 21
        inexistente.Text = "SIN DATOS"
        ' 
        ' txtFlag
        ' 
        txtFlag.Location = New Point(710, 430)
        txtFlag.Name = "txtFlag"
        txtFlag.Size = New Size(125, 27)
        txtFlag.TabIndex = 22
        ' 
        ' rbtEliminar
        ' 
        rbtEliminar.AutoSize = True
        rbtEliminar.Location = New Point(517, 79)
        rbtEliminar.Name = "rbtEliminar"
        rbtEliminar.Size = New Size(85, 24)
        rbtEliminar.TabIndex = 26
        rbtEliminar.Text = "Eliminar"
        rbtEliminar.UseVisualStyleBackColor = True
        ' 
        ' txtbuscar
        ' 
        txtbuscar.Location = New Point(730, 115)
        txtbuscar.Name = "txtbuscar"
        txtbuscar.Size = New Size(62, 27)
        txtbuscar.TabIndex = 25
        ' 
        ' cbocampo
        ' 
        cbocampo.FormattingEnabled = True
        cbocampo.Items.AddRange(New Object() {"IdPadre", "Nombre", "Apellido"})
        cbocampo.Location = New Point(523, 112)
        cbocampo.Name = "cbocampo"
        cbocampo.Size = New Size(151, 28)
        cbocampo.TabIndex = 24
        cbocampo.Text = "IdPadre"
        ' 
        ' DataListado
        ' 
        DataListado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataListado.Columns.AddRange(New DataGridViewColumn() {Eliminar})
        DataListado.Location = New Point(523, 164)
        DataListado.Name = "DataListado"
        DataListado.RowHeadersWidth = 51
        DataListado.Size = New Size(494, 353)
        DataListado.TabIndex = 23
        ' 
        ' Eliminar
        ' 
        Eliminar.HeaderText = "Eliminar"
        Eliminar.MinimumWidth = 6
        Eliminar.Name = "Eliminar"
        Eliminar.Width = 125
        ' 
        ' frmEstudianteApoderado
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1354, 711)
        Controls.Add(inexistente)
        Controls.Add(txtFlag)
        Controls.Add(rbtEliminar)
        Controls.Add(txtbuscar)
        Controls.Add(cbocampo)
        Controls.Add(DataListado)
        Controls.Add(GroupBox1)
        Name = "frmEstudianteApoderado"
        Text = "frmEstudianteApoderado"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtIdApo As TextBox
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnSalir As Button
    Friend WithEvents btnEliminarApo As Button
    Friend WithEvents btnEditar As Button
    Friend WithEvents btnRegistarApo As Button
    Friend WithEvents inexistente As Label
    Friend WithEvents txtFlag As TextBox
    Friend WithEvents rbtEliminar As CheckBox
    Friend WithEvents txtbuscar As TextBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents DataListado As DataGridView
    Friend WithEvents Eliminar As DataGridViewTextBoxColumn
End Class

