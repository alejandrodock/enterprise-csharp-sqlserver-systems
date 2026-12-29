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
        GroupBox1 = New GroupBox()
        btnCurso = New Button()
        btnEstudiante = New Button()
        cboGestion = New ComboBox()
        rbtNuevo = New RadioButton()
        rbtAntiguo = New RadioButton()
        lblHoraI = New Label()
        Label7 = New Label()
        Label9 = New Label()
        Label4 = New Label()
        txtCurso = New TextBox()
        Label1 = New Label()
        txtEstudiante = New TextBox()
        txtCodigoIns = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        btnCancelar = New Button()
        btnEliminar = New Button()
        btnModificar = New Button()
        btnGuardar = New Button()
        Label5 = New Label()
        lblFecha = New Label()
        txtBuscar = New TextBox()
        rbtEliminar = New CheckBox()
        cbocampo = New ComboBox()
        DataListado = New DataGridView()
        Eliminar = New DataGridViewTextBoxColumn()
        btnLimpiar = New Button()
        inexistente = New Label()
        GroupBox1.SuspendLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnCurso)
        GroupBox1.Controls.Add(btnEstudiante)
        GroupBox1.Controls.Add(cboGestion)
        GroupBox1.Controls.Add(rbtNuevo)
        GroupBox1.Controls.Add(rbtAntiguo)
        GroupBox1.Controls.Add(lblHoraI)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtCurso)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(txtEstudiante)
        GroupBox1.Controls.Add(txtCodigoIns)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(btnCancelar)
        GroupBox1.Controls.Add(btnEliminar)
        GroupBox1.Controls.Add(btnModificar)
        GroupBox1.Controls.Add(btnGuardar)
        GroupBox1.Location = New Point(31, 72)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(461, 505)
        GroupBox1.TabIndex = 25
        GroupBox1.TabStop = False
        GroupBox1.Text = "ESTUDIANTE"
        ' 
        ' btnCurso
        ' 
        btnCurso.Location = New Point(324, 147)
        btnCurso.Name = "btnCurso"
        btnCurso.Size = New Size(43, 29)
        btnCurso.TabIndex = 35
        btnCurso.Text = "..."
        btnCurso.UseVisualStyleBackColor = True
        ' 
        ' btnEstudiante
        ' 
        btnEstudiante.Location = New Point(324, 96)
        btnEstudiante.Name = "btnEstudiante"
        btnEstudiante.Size = New Size(43, 29)
        btnEstudiante.TabIndex = 34
        btnEstudiante.Text = "..."
        btnEstudiante.UseVisualStyleBackColor = True
        ' 
        ' cboGestion
        ' 
        cboGestion.FormattingEnabled = True
        cboGestion.Items.AddRange(New Object() {"1/2024", "2/2024"})
        cboGestion.Location = New Point(166, 256)
        cboGestion.Name = "cboGestion"
        cboGestion.Size = New Size(151, 28)
        cboGestion.TabIndex = 33
        ' 
        ' rbtNuevo
        ' 
        rbtNuevo.AutoSize = True
        rbtNuevo.Location = New Point(297, 200)
        rbtNuevo.Name = "rbtNuevo"
        rbtNuevo.Size = New Size(79, 24)
        rbtNuevo.TabIndex = 30
        rbtNuevo.TabStop = True
        rbtNuevo.Text = "NUEVO"
        rbtNuevo.UseVisualStyleBackColor = True
        ' 
        ' rbtAntiguo
        ' 
        rbtAntiguo.AutoSize = True
        rbtAntiguo.Location = New Point(193, 200)
        rbtAntiguo.Name = "rbtAntiguo"
        rbtAntiguo.Size = New Size(94, 24)
        rbtAntiguo.TabIndex = 29
        rbtAntiguo.TabStop = True
        rbtAntiguo.Text = "ANTIGUO"
        rbtAntiguo.UseVisualStyleBackColor = True
        ' 
        ' lblHoraI
        ' 
        lblHoraI.AutoSize = True
        lblHoraI.Location = New Point(144, 465)
        lblHoraI.Name = "lblHoraI"
        lblHoraI.Size = New Size(47, 20)
        lblHoraI.TabIndex = 28
        lblHoraI.Text = "Fecha"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(22, 264)
        Label7.Name = "Label7"
        Label7.Size = New Size(59, 20)
        Label7.TabIndex = 12
        Label7.Text = "Gestion"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(22, 465)
        Label9.Name = "Label9"
        Label9.Size = New Size(116, 20)
        Label9.TabIndex = 27
        Label9.Text = "Hora de Ingreso"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(22, 206)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 20)
        Label4.TabIndex = 11
        Label4.Text = "Tipo de Matricula"
        ' 
        ' txtCurso
        ' 
        txtCurso.Location = New Point(166, 140)
        txtCurso.Name = "txtCurso"
        txtCurso.Size = New Size(125, 27)
        txtCurso.TabIndex = 10
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(22, 147)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 20)
        Label1.TabIndex = 9
        Label1.Text = "Curso"
        ' 
        ' txtEstudiante
        ' 
        txtEstudiante.Location = New Point(166, 89)
        txtEstudiante.Name = "txtEstudiante"
        txtEstudiante.Size = New Size(125, 27)
        txtEstudiante.TabIndex = 8
        ' 
        ' txtCodigoIns
        ' 
        txtCodigoIns.Location = New Point(166, 44)
        txtCodigoIns.Name = "txtCodigoIns"
        txtCodigoIns.Size = New Size(125, 27)
        txtCodigoIns.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(22, 96)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 20)
        Label3.TabIndex = 5
        Label3.Text = "Estudiante"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(22, 44)
        Label2.Name = "Label2"
        Label2.Size = New Size(114, 20)
        Label2.TabIndex = 4
        Label2.Text = "Cod. Inscripcion"
        ' 
        ' btnCancelar
        ' 
        btnCancelar.Location = New Point(297, 413)
        btnCancelar.Name = "btnCancelar"
        btnCancelar.Size = New Size(94, 29)
        btnCancelar.TabIndex = 3
        btnCancelar.Text = "CANCELAR"
        btnCancelar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(297, 327)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(94, 29)
        btnEliminar.TabIndex = 2
        btnEliminar.Text = "ELIMINAR"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' btnModificar
        ' 
        btnModificar.Location = New Point(166, 327)
        btnModificar.Name = "btnModificar"
        btnModificar.Size = New Size(94, 29)
        btnModificar.TabIndex = 1
        btnModificar.Text = "MODIFICAR"
        btnModificar.UseVisualStyleBackColor = True
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Location = New Point(42, 327)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(94, 29)
        btnGuardar.TabIndex = 0
        btnGuardar.Text = "GUARDAR"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(53, 29)
        Label5.Name = "Label5"
        Label5.Size = New Size(47, 20)
        Label5.TabIndex = 15
        Label5.Text = "Fecha"
        ' 
        ' lblFecha
        ' 
        lblFecha.AutoSize = True
        lblFecha.Location = New Point(145, 29)
        lblFecha.Name = "lblFecha"
        lblFecha.Size = New Size(47, 20)
        lblFecha.TabIndex = 26
        lblFecha.Text = "Fecha"
        ' 
        ' txtBuscar
        ' 
        txtBuscar.Location = New Point(696, 152)
        txtBuscar.Name = "txtBuscar"
        txtBuscar.Size = New Size(125, 27)
        txtBuscar.TabIndex = 29
        ' 
        ' rbtEliminar
        ' 
        rbtEliminar.AutoSize = True
        rbtEliminar.Location = New Point(516, 119)
        rbtEliminar.Name = "rbtEliminar"
        rbtEliminar.Size = New Size(85, 24)
        rbtEliminar.TabIndex = 32
        rbtEliminar.Text = "Eliminar"
        rbtEliminar.UseVisualStyleBackColor = True
        ' 
        ' cbocampo
        ' 
        cbocampo.FormattingEnabled = True
        cbocampo.Items.AddRange(New Object() {"Cod_Inscripcion", "cod_cur", "cod_est", "gestion", "fecha"})
        cbocampo.Location = New Point(522, 152)
        cbocampo.Name = "cbocampo"
        cbocampo.Size = New Size(151, 28)
        cbocampo.TabIndex = 31
        cbocampo.Text = "Cod_Inscripcion"
        ' 
        ' DataListado
        ' 
        DataListado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataListado.Columns.AddRange(New DataGridViewColumn() {Eliminar})
        DataListado.Location = New Point(522, 212)
        DataListado.Name = "DataListado"
        DataListado.RowHeadersWidth = 51
        DataListado.Size = New Size(437, 188)
        DataListado.TabIndex = 30
        ' 
        ' Eliminar
        ' 
        Eliminar.HeaderText = "Eliminar"
        Eliminar.MinimumWidth = 6
        Eliminar.Name = "Eliminar"
        Eliminar.Width = 125
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Location = New Point(522, 432)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(94, 29)
        btnLimpiar.TabIndex = 29
        btnLimpiar.Text = "LIMPIAR"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' inexistente
        ' 
        inexistente.AutoSize = True
        inexistente.Location = New Point(522, 485)
        inexistente.Name = "inexistente"
        inexistente.Size = New Size(59, 20)
        inexistente.TabIndex = 34
        inexistente.Text = "Gestion"
        ' 
        ' frm_Matricula
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1084, 677)
        Controls.Add(inexistente)
        Controls.Add(btnLimpiar)
        Controls.Add(txtBuscar)
        Controls.Add(rbtEliminar)
        Controls.Add(cbocampo)
        Controls.Add(DataListado)
        Controls.Add(lblFecha)
        Controls.Add(Label5)
        Controls.Add(GroupBox1)
        Name = "frm_Matricula"
        Text = "frm_Matricula"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblHoraI As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCurso As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtEstudiante As TextBox
    Friend WithEvents txtCodigoIns As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnCancelar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents lblFecha As Label
    Friend WithEvents cboGestion As ComboBox
    Friend WithEvents rbtNuevo As RadioButton
    Friend WithEvents rbtAntiguo As RadioButton
    Friend WithEvents txtBuscar As TextBox
    Friend WithEvents rbtEliminar As CheckBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents DataListado As DataGridView
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents inexistente As Label
    Friend WithEvents btnCurso As Button
    Friend WithEvents btnEstudiante As Button
    Friend WithEvents Eliminar As DataGridViewTextBoxColumn
End Class

