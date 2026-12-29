<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_Curso
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        rbtEliminar = New CheckBox()
        txtbuscar = New TextBox()
        cbocampo = New ComboBox()
        GroupBox1 = New GroupBox()
        txtNombre = New TextBox()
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
        inexistente = New Label()
        GroupBox1.SuspendLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' rbtEliminar
        ' 
        rbtEliminar.AutoSize = True
        rbtEliminar.Location = New Point(517, 75)
        rbtEliminar.Name = "rbtEliminar"
        rbtEliminar.Size = New Size(85, 24)
        rbtEliminar.TabIndex = 20
        rbtEliminar.Text = "Eliminar"
        rbtEliminar.UseVisualStyleBackColor = True
        ' 
        ' txtbuscar
        ' 
        txtbuscar.Location = New Point(730, 111)
        txtbuscar.Name = "txtbuscar"
        txtbuscar.Size = New Size(62, 27)
        txtbuscar.TabIndex = 19
        ' 
        ' cbocampo
        ' 
        cbocampo.FormattingEnabled = True
        cbocampo.Items.AddRange(New Object() {"codCurso"})
        cbocampo.Location = New Point(523, 108)
        cbocampo.Name = "cbocampo"
        cbocampo.Size = New Size(151, 28)
        cbocampo.TabIndex = 18
        cbocampo.Text = "codCurso"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtNombre)
        GroupBox1.Controls.Add(txtCodEstudiante)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(btnCerrar)
        GroupBox1.Controls.Add(btnEliminar)
        GroupBox1.Controls.Add(btnEditar)
        GroupBox1.Controls.Add(btnRegistrar)
        GroupBox1.Location = New Point(117, 108)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(297, 317)
        GroupBox1.TabIndex = 17
        GroupBox1.TabStop = False
        GroupBox1.Text = "CURSO"
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(166, 89)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(125, 27)
        txtNombre.TabIndex = 8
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
        Label2.Size = New Size(103, 20)
        Label2.TabIndex = 4
        Label2.Text = "Codigo  Curso"
        ' 
        ' btnCerrar
        ' 
        btnCerrar.Location = New Point(175, 258)
        btnCerrar.Name = "btnCerrar"
        btnCerrar.Size = New Size(94, 29)
        btnCerrar.TabIndex = 3
        btnCerrar.Text = "CERRAR"
        btnCerrar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(22, 258)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(94, 29)
        btnEliminar.TabIndex = 2
        btnEliminar.Text = "ELIMINAR"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' btnEditar
        ' 
        btnEditar.Location = New Point(175, 191)
        btnEditar.Name = "btnEditar"
        btnEditar.Size = New Size(94, 29)
        btnEditar.TabIndex = 1
        btnEditar.Text = "EDITAR"
        btnEditar.UseVisualStyleBackColor = True
        ' 
        ' btnRegistrar
        ' 
        btnRegistrar.Location = New Point(22, 191)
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
        DataListado.Location = New Point(505, 175)
        DataListado.Name = "DataListado"
        DataListado.RowHeadersWidth = 51
        DataListado.Size = New Size(507, 329)
        DataListado.TabIndex = 16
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
        txtFlag.Location = New Point(700, 433)
        txtFlag.Name = "txtFlag"
        txtFlag.Size = New Size(125, 27)
        txtFlag.TabIndex = 9
        ' 
        ' inexistente
        ' 
        inexistente.AutoSize = True
        inexistente.Location = New Point(721, 473)
        inexistente.Name = "inexistente"
        inexistente.Size = New Size(82, 20)
        inexistente.TabIndex = 9
        inexistente.Text = "SIN DATOS"
        ' 
        ' frm_Curso
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1037, 552)
        Controls.Add(inexistente)
        Controls.Add(txtFlag)
        Controls.Add(rbtEliminar)
        Controls.Add(txtbuscar)
        Controls.Add(cbocampo)
        Controls.Add(GroupBox1)
        Controls.Add(DataListado)
        Name = "frm_Curso"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(DataListado, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents rbtEliminar As CheckBox
    Friend WithEvents txtbuscar As TextBox
    Friend WithEvents cbocampo As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtCodEstudiante As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnCerrar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnEditar As Button
    Friend WithEvents btnRegistrar As Button
    Friend WithEvents DataListado As DataGridView
    Friend WithEvents txtFlag As TextBox
    Friend WithEvents inexistente As Label
    Friend WithEvents Eliminar As DataGridViewCheckBoxColumn

End Class

