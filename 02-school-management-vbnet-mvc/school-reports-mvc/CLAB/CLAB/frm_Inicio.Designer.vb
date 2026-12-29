<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_Inicio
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.btnMatricula = New System.Windows.Forms.Button()
        Me.btnCurso = New System.Windows.Forms.Button()
        Me.btnEstudiante = New System.Windows.Forms.Button()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.Label2.Location = New System.Drawing.Point(375, 16)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(321, 18)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "IVAN ALEJANDRO MENDOZA MENDOZA"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(8, 16)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(359, 29)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "SISTEMA DE MATRICULACION"
        '
        'Panel
        '
        Me.Panel.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Panel.Location = New System.Drawing.Point(294, 49)
        Me.Panel.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel.Name = "Panel"
        Me.Panel.Size = New System.Drawing.Size(1382, 814)
        Me.Panel.TabIndex = 5
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Panel3.Controls.Add(Me.btnSalir)
        Me.Panel3.Controls.Add(Me.btnMatricula)
        Me.Panel3.Controls.Add(Me.btnCurso)
        Me.Panel3.Controls.Add(Me.btnEstudiante)
        Me.Panel3.Location = New System.Drawing.Point(13, 49)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(273, 814)
        Me.Panel3.TabIndex = 4
        '
        'btnSalir
        '
        Me.btnSalir.Location = New System.Drawing.Point(60, 352)
        Me.btnSalir.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(152, 76)
        Me.btnSalir.TabIndex = 3
        Me.btnSalir.Text = "SALIR"
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'btnMatricula
        '
        Me.btnMatricula.Location = New System.Drawing.Point(60, 247)
        Me.btnMatricula.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMatricula.Name = "btnMatricula"
        Me.btnMatricula.Size = New System.Drawing.Size(152, 76)
        Me.btnMatricula.TabIndex = 2
        Me.btnMatricula.Text = "MATRICULA"
        Me.btnMatricula.UseVisualStyleBackColor = True
        '
        'btnCurso
        '
        Me.btnCurso.Location = New System.Drawing.Point(60, 144)
        Me.btnCurso.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCurso.Name = "btnCurso"
        Me.btnCurso.Size = New System.Drawing.Size(152, 76)
        Me.btnCurso.TabIndex = 1
        Me.btnCurso.Text = "CURSO"
        Me.btnCurso.UseVisualStyleBackColor = True
        '
        'btnEstudiante
        '
        Me.btnEstudiante.Location = New System.Drawing.Point(60, 38)
        Me.btnEstudiante.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEstudiante.Name = "btnEstudiante"
        Me.btnEstudiante.Size = New System.Drawing.Size(152, 76)
        Me.btnEstudiante.TabIndex = 0
        Me.btnEstudiante.Text = "ESTUDIANTE"
        Me.btnEstudiante.UseVisualStyleBackColor = True
        '
        'frm_Inicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1689, 876)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel)
        Me.Controls.Add(Me.Panel3)
        Me.Name = "frm_Inicio"
        Me.Text = "frm_Inicio"
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnSalir As Button
    Friend WithEvents btnMatricula As Button
    Friend WithEvents btnCurso As Button
    Friend WithEvents btnEstudiante As Button
End Class

