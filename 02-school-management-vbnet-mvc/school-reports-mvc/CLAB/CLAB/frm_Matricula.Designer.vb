<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_Matricula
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
        Me.inexistente = New System.Windows.Forms.Label()
        Me.btnCurso = New System.Windows.Forms.Button()
        Me.btnEstudiante = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.DataListado = New System.Windows.Forms.DataGridView()
        Me.cod_cur = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cod_est = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tipo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gestion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtbuscar = New System.Windows.Forms.TextBox()
        Me.cbocampo = New System.Windows.Forms.ComboBox()
        Me.rbtEliminar = New System.Windows.Forms.CheckBox()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.lblHoraI = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnModificar = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.rbtNuevo = New System.Windows.Forms.RadioButton()
        Me.rbtAntiguo = New System.Windows.Forms.RadioButton()
        Me.cboGestion = New System.Windows.Forms.ComboBox()
        Me.txtCurso = New System.Windows.Forms.TextBox()
        Me.txtEstudiante = New System.Windows.Forms.TextBox()
        Me.txtCodigoIns = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.DataListado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.inexistente)
        Me.Panel1.Controls.Add(Me.btnCurso)
        Me.Panel1.Controls.Add(Me.btnEstudiante)
        Me.Panel1.Controls.Add(Me.btnLimpiar)
        Me.Panel1.Controls.Add(Me.DataListado)
        Me.Panel1.Controls.Add(Me.txtbuscar)
        Me.Panel1.Controls.Add(Me.cbocampo)
        Me.Panel1.Controls.Add(Me.rbtEliminar)
        Me.Panel1.Controls.Add(Me.btnCancelar)
        Me.Panel1.Controls.Add(Me.lblHoraI)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.btnEliminar)
        Me.Panel1.Controls.Add(Me.btnModificar)
        Me.Panel1.Controls.Add(Me.btnGuardar)
        Me.Panel1.Controls.Add(Me.rbtNuevo)
        Me.Panel1.Controls.Add(Me.rbtAntiguo)
        Me.Panel1.Controls.Add(Me.cboGestion)
        Me.Panel1.Controls.Add(Me.txtCurso)
        Me.Panel1.Controls.Add(Me.txtEstudiante)
        Me.Panel1.Controls.Add(Me.txtCodigoIns)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.lblFecha)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(3, 2)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1307, 618)
        Me.Panel1.TabIndex = 1
        '
        'inexistente
        '
        Me.inexistente.AutoSize = True
        Me.inexistente.Location = New System.Drawing.Point(881, 347)
        Me.inexistente.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.inexistente.Name = "inexistente"
        Me.inexistente.Size = New System.Drawing.Size(59, 17)
        Me.inexistente.TabIndex = 27
        Me.inexistente.Text = "Label10"
        '
        'btnCurso
        '
        Me.btnCurso.Location = New System.Drawing.Point(431, 299)
        Me.btnCurso.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCurso.Name = "btnCurso"
        Me.btnCurso.Size = New System.Drawing.Size(100, 28)
        Me.btnCurso.TabIndex = 26
        Me.btnCurso.Text = "..."
        Me.btnCurso.UseVisualStyleBackColor = True
        '
        'btnEstudiante
        '
        Me.btnEstudiante.Location = New System.Drawing.Point(431, 249)
        Me.btnEstudiante.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEstudiante.Name = "btnEstudiante"
        Me.btnEstudiante.Size = New System.Drawing.Size(100, 28)
        Me.btnEstudiante.TabIndex = 25
        Me.btnEstudiante.Text = "..."
        Me.btnEstudiante.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Location = New System.Drawing.Point(994, 515)
        Me.btnLimpiar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(100, 28)
        Me.btnLimpiar.TabIndex = 24
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'DataListado
        '
        Me.DataListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataListado.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cod_cur, Me.cod_est, Me.tipo, Me.gestion, Me.fecha})
        Me.DataListado.Location = New System.Drawing.Point(562, 262)
        Me.DataListado.Margin = New System.Windows.Forms.Padding(4)
        Me.DataListado.Name = "DataListado"
        Me.DataListado.Size = New System.Drawing.Size(709, 185)
        Me.DataListado.TabIndex = 23
        '
        'cod_cur
        '
        Me.cod_cur.HeaderText = "cod_cur"
        Me.cod_cur.Name = "cod_cur"
        '
        'cod_est
        '
        Me.cod_est.HeaderText = "cod_est"
        Me.cod_est.Name = "cod_est"
        '
        'tipo
        '
        Me.tipo.HeaderText = "tipo"
        Me.tipo.Name = "tipo"
        '
        'gestion
        '
        Me.gestion.HeaderText = "gestion"
        Me.gestion.Name = "gestion"
        '
        'fecha
        '
        Me.fecha.HeaderText = "fecha"
        Me.fecha.Name = "fecha"
        '
        'txtbuscar
        '
        Me.txtbuscar.Location = New System.Drawing.Point(750, 192)
        Me.txtbuscar.Margin = New System.Windows.Forms.Padding(4)
        Me.txtbuscar.Name = "txtbuscar"
        Me.txtbuscar.Size = New System.Drawing.Size(132, 22)
        Me.txtbuscar.TabIndex = 22
        '
        'cbocampo
        '
        Me.cbocampo.AutoCompleteCustomSource.AddRange(New String() {"cod_cur", "cod_est", "tipo", "gestion", "fecha"})
        Me.cbocampo.FormattingEnabled = True
        Me.cbocampo.Items.AddRange(New Object() {"Cod_Inscripcion", "cod_cur", "cod_est", "gestion", "fecha"})
        Me.cbocampo.Location = New System.Drawing.Point(562, 192)
        Me.cbocampo.Margin = New System.Windows.Forms.Padding(4)
        Me.cbocampo.Name = "cbocampo"
        Me.cbocampo.Size = New System.Drawing.Size(160, 24)
        Me.cbocampo.TabIndex = 21
        Me.cbocampo.Text = "Cod_Inscripcion"
        '
        'rbtEliminar
        '
        Me.rbtEliminar.AutoSize = True
        Me.rbtEliminar.Location = New System.Drawing.Point(562, 146)
        Me.rbtEliminar.Margin = New System.Windows.Forms.Padding(4)
        Me.rbtEliminar.Name = "rbtEliminar"
        Me.rbtEliminar.Size = New System.Drawing.Size(80, 21)
        Me.rbtEliminar.TabIndex = 20
        Me.rbtEliminar.Text = "Eliminar"
        Me.rbtEliminar.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(379, 508)
        Me.btnCancelar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(100, 28)
        Me.btnCancelar.TabIndex = 19
        Me.btnCancelar.Text = "Salir"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'lblHoraI
        '
        Me.lblHoraI.AutoSize = True
        Me.lblHoraI.Location = New System.Drawing.Point(139, 539)
        Me.lblHoraI.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblHoraI.Name = "lblHoraI"
        Me.lblHoraI.Size = New System.Drawing.Size(51, 17)
        Me.lblHoraI.TabIndex = 18
        Me.lblHoraI.Text = "Label9"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(119, 508)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(110, 17)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Hora de Ingreso"
        '
        'btnEliminar
        '
        Me.btnEliminar.Location = New System.Drawing.Point(379, 448)
        Me.btnEliminar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(100, 28)
        Me.btnEliminar.TabIndex = 16
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'btnModificar
        '
        Me.btnModificar.Location = New System.Drawing.Point(253, 448)
        Me.btnModificar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnModificar.Name = "btnModificar"
        Me.btnModificar.Size = New System.Drawing.Size(100, 28)
        Me.btnModificar.TabIndex = 15
        Me.btnModificar.Text = "Modificar"
        Me.btnModificar.UseVisualStyleBackColor = True
        '
        'btnGuardar
        '
        Me.btnGuardar.Location = New System.Drawing.Point(127, 448)
        Me.btnGuardar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(100, 28)
        Me.btnGuardar.TabIndex = 14
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'rbtNuevo
        '
        Me.rbtNuevo.AutoSize = True
        Me.rbtNuevo.Location = New System.Drawing.Point(395, 339)
        Me.rbtNuevo.Margin = New System.Windows.Forms.Padding(4)
        Me.rbtNuevo.Name = "rbtNuevo"
        Me.rbtNuevo.Size = New System.Drawing.Size(78, 21)
        Me.rbtNuevo.TabIndex = 13
        Me.rbtNuevo.TabStop = True
        Me.rbtNuevo.Text = "NUEVO"
        Me.rbtNuevo.UseVisualStyleBackColor = True
        '
        'rbtAntiguo
        '
        Me.rbtAntiguo.AutoSize = True
        Me.rbtAntiguo.Location = New System.Drawing.Point(271, 339)
        Me.rbtAntiguo.Margin = New System.Windows.Forms.Padding(4)
        Me.rbtAntiguo.Name = "rbtAntiguo"
        Me.rbtAntiguo.Size = New System.Drawing.Size(92, 21)
        Me.rbtAntiguo.TabIndex = 12
        Me.rbtAntiguo.TabStop = True
        Me.rbtAntiguo.Text = "ANTIGUO"
        Me.rbtAntiguo.UseVisualStyleBackColor = True
        '
        'cboGestion
        '
        Me.cboGestion.FormattingEnabled = True
        Me.cboGestion.Items.AddRange(New Object() {"1/2023", "2/2023", "1/2024"})
        Me.cboGestion.Location = New System.Drawing.Point(271, 384)
        Me.cboGestion.Margin = New System.Windows.Forms.Padding(4)
        Me.cboGestion.Name = "cboGestion"
        Me.cboGestion.Size = New System.Drawing.Size(132, 24)
        Me.cboGestion.TabIndex = 11
        '
        'txtCurso
        '
        Me.txtCurso.Location = New System.Drawing.Point(271, 299)
        Me.txtCurso.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCurso.Name = "txtCurso"
        Me.txtCurso.Size = New System.Drawing.Size(132, 22)
        Me.txtCurso.TabIndex = 9
        '
        'txtEstudiante
        '
        Me.txtEstudiante.Location = New System.Drawing.Point(271, 253)
        Me.txtEstudiante.Margin = New System.Windows.Forms.Padding(4)
        Me.txtEstudiante.Name = "txtEstudiante"
        Me.txtEstudiante.Size = New System.Drawing.Size(132, 22)
        Me.txtEstudiante.TabIndex = 8
        '
        'txtCodigoIns
        '
        Me.txtCodigoIns.Location = New System.Drawing.Point(271, 211)
        Me.txtCodigoIns.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCodigoIns.Name = "txtCodigoIns"
        Me.txtCodigoIns.Size = New System.Drawing.Size(132, 22)
        Me.txtCodigoIns.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(115, 384)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 17)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Gestion"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(115, 339)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(117, 17)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Tipo de Matricula"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(115, 302)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 17)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Curso"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(115, 262)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 17)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Estudiante"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(115, 220)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(147, 17)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Codigo de inscripcion "
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(189, 151)
        Me.lblFecha.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(51, 17)
        Me.lblFecha.TabIndex = 1
        Me.lblFecha.Text = "Label2"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(101, 151)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(564, 469)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(158, 56)
        Me.Button1.TabIndex = 28
        Me.Button1.Text = "VER REPORTE"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'frm_Matricula
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1332, 648)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frm_Matricula"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frm_Matricula"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataListado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents inexistente As Label
    Friend WithEvents btnCurso As Button
    Friend WithEvents btnEstudiante As Button
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents DataListado As DataGridView
    Friend WithEvents cod_cur As DataGridViewTextBoxColumn
    Friend WithEvents cod_est As DataGridViewTextBoxColumn
    Friend WithEvents tipo As DataGridViewTextBoxColumn
    Friend WithEvents gestion As DataGridViewTextBoxColumn
    Friend WithEvents fecha As DataGridViewTextBoxColumn
    Friend WithEvents txtbuscar As TextBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents rbtEliminar As CheckBox
    Friend WithEvents btnCancelar As Button
    Friend WithEvents lblHoraI As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents rbtNuevo As RadioButton
    Friend WithEvents rbtAntiguo As RadioButton
    Friend WithEvents cboGestion As ComboBox
    Friend WithEvents txtCurso As TextBox
    Friend WithEvents txtEstudiante As TextBox
    Friend WithEvents txtCodigoIns As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblFecha As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
End Class

