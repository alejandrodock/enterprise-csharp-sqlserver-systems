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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtFlag = New System.Windows.Forms.TextBox()
        Me.inexistente = New System.Windows.Forms.Label()
        Me.DataListado = New System.Windows.Forms.DataGridView()
        Me.Nom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Ape = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IdPadre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtbuscar = New System.Windows.Forms.TextBox()
        Me.cbocampo = New System.Windows.Forms.ComboBox()
        Me.rbtEliminar = New System.Windows.Forms.CheckBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnCerrar = New System.Windows.Forms.Button()
        Me.btnEditar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnRegistrar = New System.Windows.Forms.Button()
        Me.btnApoderado = New System.Windows.Forms.Button()
        Me.txtNombreApo = New System.Windows.Forms.TextBox()
        Me.txtIdApo = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.txtCodEstudiante = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.DataListado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.txtFlag)
        Me.Panel1.Controls.Add(Me.inexistente)
        Me.Panel1.Controls.Add(Me.DataListado)
        Me.Panel1.Controls.Add(Me.txtbuscar)
        Me.Panel1.Controls.Add(Me.cbocampo)
        Me.Panel1.Controls.Add(Me.rbtEliminar)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Location = New System.Drawing.Point(-101, -1)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1469, 773)
        Me.Panel1.TabIndex = 1
        '
        'txtFlag
        '
        Me.txtFlag.Location = New System.Drawing.Point(980, 397)
        Me.txtFlag.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFlag.Name = "txtFlag"
        Me.txtFlag.Size = New System.Drawing.Size(132, 22)
        Me.txtFlag.TabIndex = 6
        '
        'inexistente
        '
        Me.inexistente.AutoSize = True
        Me.inexistente.Location = New System.Drawing.Point(1009, 362)
        Me.inexistente.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.inexistente.Name = "inexistente"
        Me.inexistente.Size = New System.Drawing.Size(51, 17)
        Me.inexistente.TabIndex = 5
        Me.inexistente.Text = "Label5"
        '
        'DataListado
        '
        Me.DataListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataListado.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Nom, Me.Ape, Me.IdPadre})
        Me.DataListado.Location = New System.Drawing.Point(777, 270)
        Me.DataListado.Margin = New System.Windows.Forms.Padding(4)
        Me.DataListado.Name = "DataListado"
        Me.DataListado.Size = New System.Drawing.Size(457, 190)
        Me.DataListado.TabIndex = 4
        '
        'Nom
        '
        Me.Nom.HeaderText = "Nom"
        Me.Nom.Name = "Nom"
        '
        'Ape
        '
        Me.Ape.HeaderText = "Ape"
        Me.Ape.Name = "Ape"
        '
        'IdPadre
        '
        Me.IdPadre.HeaderText = "IdPadre"
        Me.IdPadre.Name = "IdPadre"
        '
        'txtbuscar
        '
        Me.txtbuscar.Location = New System.Drawing.Point(964, 227)
        Me.txtbuscar.Margin = New System.Windows.Forms.Padding(4)
        Me.txtbuscar.Name = "txtbuscar"
        Me.txtbuscar.Size = New System.Drawing.Size(132, 22)
        Me.txtbuscar.TabIndex = 3
        '
        'cbocampo
        '
        Me.cbocampo.FormattingEnabled = True
        Me.cbocampo.Items.AddRange(New Object() {"codEstudiante", "Nom", "Ape"})
        Me.cbocampo.Location = New System.Drawing.Point(783, 226)
        Me.cbocampo.Margin = New System.Windows.Forms.Padding(4)
        Me.cbocampo.Name = "cbocampo"
        Me.cbocampo.Size = New System.Drawing.Size(160, 24)
        Me.cbocampo.TabIndex = 2
        Me.cbocampo.Text = "codEstudiante"
        '
        'rbtEliminar
        '
        Me.rbtEliminar.AutoSize = True
        Me.rbtEliminar.Location = New System.Drawing.Point(783, 179)
        Me.rbtEliminar.Margin = New System.Windows.Forms.Padding(4)
        Me.rbtEliminar.Name = "rbtEliminar"
        Me.rbtEliminar.Size = New System.Drawing.Size(80, 21)
        Me.rbtEliminar.TabIndex = 1
        Me.rbtEliminar.Text = "Eliminar"
        Me.rbtEliminar.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnCerrar)
        Me.GroupBox1.Controls.Add(Me.btnEditar)
        Me.GroupBox1.Controls.Add(Me.btnEliminar)
        Me.GroupBox1.Controls.Add(Me.btnRegistrar)
        Me.GroupBox1.Controls.Add(Me.btnApoderado)
        Me.GroupBox1.Controls.Add(Me.txtNombreApo)
        Me.GroupBox1.Controls.Add(Me.txtIdApo)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtApellido)
        Me.GroupBox1.Controls.Add(Me.txtNombre)
        Me.GroupBox1.Controls.Add(Me.txtCodEstudiante)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(269, 179)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(473, 332)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "ESTUDIANTE"
        '
        'btnCerrar
        '
        Me.btnCerrar.Location = New System.Drawing.Point(247, 283)
        Me.btnCerrar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(100, 28)
        Me.btnCerrar.TabIndex = 13
        Me.btnCerrar.Text = "CERRAR"
        Me.btnCerrar.UseVisualStyleBackColor = True
        '
        'btnEditar
        '
        Me.btnEditar.Location = New System.Drawing.Point(76, 283)
        Me.btnEditar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEditar.Name = "btnEditar"
        Me.btnEditar.Size = New System.Drawing.Size(120, 28)
        Me.btnEditar.TabIndex = 12
        Me.btnEditar.Text = "EDITAR"
        Me.btnEditar.UseVisualStyleBackColor = True
        '
        'btnEliminar
        '
        Me.btnEliminar.Location = New System.Drawing.Point(247, 230)
        Me.btnEliminar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(100, 28)
        Me.btnEliminar.TabIndex = 11
        Me.btnEliminar.Text = "ELIMINAR"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'btnRegistrar
        '
        Me.btnRegistrar.Location = New System.Drawing.Point(76, 230)
        Me.btnRegistrar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRegistrar.Name = "btnRegistrar"
        Me.btnRegistrar.Size = New System.Drawing.Size(120, 28)
        Me.btnRegistrar.TabIndex = 10
        Me.btnRegistrar.Text = "REGISTRAR"
        Me.btnRegistrar.UseVisualStyleBackColor = True
        '
        'btnApoderado
        '
        Me.btnApoderado.Location = New System.Drawing.Point(349, 177)
        Me.btnApoderado.Margin = New System.Windows.Forms.Padding(4)
        Me.btnApoderado.Name = "btnApoderado"
        Me.btnApoderado.Size = New System.Drawing.Size(100, 28)
        Me.btnApoderado.TabIndex = 9
        Me.btnApoderado.Text = "Apoderado"
        Me.btnApoderado.UseVisualStyleBackColor = True
        '
        'txtNombreApo
        '
        Me.txtNombreApo.Location = New System.Drawing.Point(224, 177)
        Me.txtNombreApo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNombreApo.Name = "txtNombreApo"
        Me.txtNombreApo.Size = New System.Drawing.Size(104, 24)
        Me.txtNombreApo.TabIndex = 8
        '
        'txtIdApo
        '
        Me.txtIdApo.Location = New System.Drawing.Point(96, 177)
        Me.txtIdApo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtIdApo.Name = "txtIdApo"
        Me.txtIdApo.Size = New System.Drawing.Size(119, 24)
        Me.txtIdApo.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(27, 183)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 18)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Padre"
        '
        'txtApellido
        '
        Me.txtApellido.Location = New System.Drawing.Point(196, 124)
        Me.txtApellido.Margin = New System.Windows.Forms.Padding(4)
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.Size = New System.Drawing.Size(215, 24)
        Me.txtApellido.TabIndex = 5
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(196, 81)
        Me.txtNombre.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(215, 24)
        Me.txtNombre.TabIndex = 4
        '
        'txtCodEstudiante
        '
        Me.txtCodEstudiante.Location = New System.Drawing.Point(196, 41)
        Me.txtCodEstudiante.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCodEstudiante.Name = "txtCodEstudiante"
        Me.txtCodEstudiante.Size = New System.Drawing.Size(215, 24)
        Me.txtCodEstudiante.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(92, 134)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 18)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Apellido"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(92, 91)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 18)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Nombre"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(27, 49)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(146, 18)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Código Estudiante"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(777, 480)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(158, 56)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "VER REPORTE"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'frm_Estudiante
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1364, 767)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frm_Estudiante"
        Me.Text = "frm_Estudiante"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataListado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtFlag As TextBox
    Friend WithEvents inexistente As Label
    Friend WithEvents DataListado As DataGridView
    Friend WithEvents Nom As DataGridViewTextBoxColumn
    Friend WithEvents Ape As DataGridViewTextBoxColumn
    Friend WithEvents IdPadre As DataGridViewTextBoxColumn
    Friend WithEvents txtbuscar As TextBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents rbtEliminar As CheckBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnCerrar As Button
    Friend WithEvents btnEditar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnRegistrar As Button
    Friend WithEvents btnApoderado As Button
    Friend WithEvents txtNombreApo As TextBox
    Friend WithEvents txtIdApo As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtCodEstudiante As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
End Class

