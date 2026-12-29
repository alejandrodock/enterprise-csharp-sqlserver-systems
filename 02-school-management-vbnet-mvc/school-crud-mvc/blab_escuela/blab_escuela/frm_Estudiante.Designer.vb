<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_Estudiante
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
        inexistente = New Label()
        txtBuscar = New TextBox()
        rbtEliminar = New CheckBox()
        cbocampo = New ComboBox()
        GroupBox1 = New GroupBox()
        txtNombre = New TextBox()
        btnApoderado = New Button()
        txtNombreApo = New TextBox()
        txtIdApo = New TextBox()
        Label4 = New Label()
        txtApellido = New TextBox()
        Label1 = New Label()
        txtCodEstudiante = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        btnCerrar = New Button()
        btnEliminar = New Button()
        btnEditar = New Button()
        btnRegistrar = New Button()
        DataListado = New DataGridView()
        Eliminar = New DataGridViewCheckBoxColumn()
        txtFlag = New TextBox()
        GroupBox1.SuspendLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' inexistente
        ' 
        inexistente.AutoSize = True
        inexistente.Location = New Point(718, 430)
        inexistente.Name = "inexistente"
        inexistente.Size = New Size(82, 20)
        inexistente.TabIndex = 21
        inexistente.Text = "SIN DATOS"
        ' 
        ' txtBuscar
        ' 
        txtBuscar.Location = New Point(632, 67)
        txtBuscar.Name = "txtBuscar"
        txtBuscar.Size = New Size(125, 27)
        txtBuscar.TabIndex = 22
        ' 
        ' rbtEliminar
        ' 
        rbtEliminar.AutoSize = True
        rbtEliminar.Location = New Point(452, 34)
        rbtEliminar.Name = "rbtEliminar"
        rbtEliminar.Size = New Size(85, 24)
        rbtEliminar.TabIndex = 26
        rbtEliminar.Text = "Eliminar"
        rbtEliminar.UseVisualStyleBackColor = True
        ' 
        ' cbocampo
        ' 
        cbocampo.FormattingEnabled = True
        cbocampo.Items.AddRange(New Object() {"codEstudiante", "Nom", "Ape"})
        cbocampo.Location = New Point(458, 67)
        cbocampo.Name = "cbocampo"
        cbocampo.Size = New Size(151, 28)
        cbocampo.TabIndex = 25
        cbocampo.Text = "codEstudiante"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtNombre)
        GroupBox1.Controls.Add(btnApoderado)
        GroupBox1.Controls.Add(txtNombreApo)
        GroupBox1.Controls.Add(txtIdApo)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtApellido)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(txtCodEstudiante)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(btnCerrar)
        GroupBox1.Controls.Add(btnEliminar)
        GroupBox1.Controls.Add(btnEditar)
        GroupBox1.Controls.Add(btnRegistrar)
        GroupBox1.Location = New Point(52, 67)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(369, 383)
        GroupBox1.TabIndex = 24
        GroupBox1.TabStop = False
        GroupBox1.Text = "ESTUDIANTE"
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(166, 96)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(125, 27)
        txtNombre.TabIndex = 15
        ' 
        ' btnApoderado
        ' 
        btnApoderado.Location = New Point(269, 189)
        btnApoderado.Name = "btnApoderado"
        btnApoderado.Size = New Size(94, 29)
        btnApoderado.TabIndex = 14
        btnApoderado.Text = "Apoderado"
        btnApoderado.UseVisualStyleBackColor = True
        ' 
        ' txtNombreApo
        ' 
        txtNombreApo.Location = New Point(175, 186)
        txtNombreApo.Name = "txtNombreApo"
        txtNombreApo.Size = New Size(72, 27)
        txtNombreApo.TabIndex = 13
        ' 
        ' txtIdApo
        ' 
        txtIdApo.Location = New Point(114, 182)
        txtIdApo.Name = "txtIdApo"
        txtIdApo.Size = New Size(39, 27)
        txtIdApo.TabIndex = 12
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(22, 189)
        Label4.Name = "Label4"
        Label4.Size = New Size(46, 20)
        Label4.TabIndex = 11
        Label4.Text = "Padre"
        ' 
        ' txtApellido
        ' 
        txtApellido.Location = New Point(166, 140)
        txtApellido.Name = "txtApellido"
        txtApellido.Size = New Size(125, 27)
        txtApellido.TabIndex = 10
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(22, 147)
        Label1.Name = "Label1"
        Label1.Size = New Size(66, 20)
        Label1.TabIndex = 9
        Label1.Text = "Apellido"
        ' 
        ' txtCodEstudiante
        ' 
        txtCodEstudiante.Location = New Point(166, 44)
        txtCodEstudiante.Name = "txtCodEstudiante"
        txtCodEstudiante.Size = New Size(125, 27)
        txtCodEstudiante.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(22, 96)
        Label3.Name = "Label3"
        Label3.Size = New Size(64, 20)
        Label3.TabIndex = 5
        Label3.Text = "Nombre"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(22, 44)
        Label2.Name = "Label2"
        Label2.Size = New Size(112, 20)
        Label2.TabIndex = 4
        Label2.Text = "Cod. Estudiante"
        ' 
        ' btnCerrar
        ' 
        btnCerrar.Location = New Point(166, 293)
        btnCerrar.Name = "btnCerrar"
        btnCerrar.Size = New Size(94, 29)
        btnCerrar.TabIndex = 3
        btnCerrar.Text = "CERRAR"
        btnCerrar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(13, 293)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(94, 29)
        btnEliminar.TabIndex = 2
        btnEliminar.Text = "ELIMINAR"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' btnEditar
        ' 
        btnEditar.Location = New Point(166, 226)
        btnEditar.Name = "btnEditar"
        btnEditar.Size = New Size(94, 29)
        btnEditar.TabIndex = 1
        btnEditar.Text = "EDITAR"
        btnEditar.UseVisualStyleBackColor = True
        ' 
        ' btnRegistrar
        ' 
        btnRegistrar.Location = New Point(13, 226)
        btnRegistrar.Name = "btnRegistrar"
        btnRegistrar.Size = New Size(94, 29)
        btnRegistrar.TabIndex = 0
        btnRegistrar.Text = "REGISTRAR"
        btnRegistrar.UseVisualStyleBackColor = True
        ' 
        ' DataListado
        ' 
        DataListado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataListado.Columns.AddRange(New DataGridViewColumn() {Eliminar})
        DataListado.Location = New Point(452, 134)
        DataListado.Name = "DataListado"
        DataListado.RowHeadersWidth = 51
        DataListado.Size = New Size(597, 336)
        DataListado.TabIndex = 23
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
        ' txtFlag
        ' 
        txtFlag.Location = New Point(682, 386)
        txtFlag.Name = "txtFlag"
        txtFlag.Size = New Size(125, 27)
        txtFlag.TabIndex = 27
        ' 
        ' frm_Estudiante
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1126, 535)
        Controls.Add(txtFlag)
        Controls.Add(inexistente)
        Controls.Add(txtBuscar)
        Controls.Add(rbtEliminar)
        Controls.Add(cbocampo)
        Controls.Add(GroupBox1)
        Controls.Add(DataListado)
        Name = "frm_Estudiante"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents inexistente As Label
    Friend WithEvents txtBuscar As TextBox
    Friend WithEvents rbtEliminar As CheckBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCodEstudiante As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnCerrar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnEditar As Button
    Friend WithEvents btnRegistrar As Button
    Friend WithEvents DataListado As DataGridView
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnApoderado As Button
    Friend WithEvents txtNombreApo As TextBox
    Friend WithEvents txtIdApo As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFlag As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents Eliminar As DataGridViewCheckBoxColumn
End Class

