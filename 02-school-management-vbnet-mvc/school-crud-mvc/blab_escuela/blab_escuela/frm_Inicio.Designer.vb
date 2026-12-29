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
        Label1 = New Label()
        panel = New Panel()
        btnMatricula = New Button()
        btnEstudiante = New Button()
        btnCurso = New Button()
        btnSalir = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(230, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 20)
        Label1.TabIndex = 14
        Label1.Text = " SISTEMA DE MATRICULAS "
        ' 
        ' panel
        ' 
        panel.Location = New Point(276, 95)
        panel.Name = "panel"
        panel.Size = New Size(1116, 712)
        panel.TabIndex = 13
        ' 
        ' btnMatricula
        ' 
        btnMatricula.Location = New Point(59, 367)
        btnMatricula.Name = "btnMatricula"
        btnMatricula.Size = New Size(117, 98)
        btnMatricula.TabIndex = 9
        btnMatricula.Text = "MATRICULA"
        btnMatricula.UseVisualStyleBackColor = True
        ' 
        ' btnEstudiante
        ' 
        btnEstudiante.Location = New Point(59, 95)
        btnEstudiante.Name = "btnEstudiante"
        btnEstudiante.Size = New Size(117, 98)
        btnEstudiante.TabIndex = 7
        btnEstudiante.Text = "ESTUDIANTE"
        btnEstudiante.UseVisualStyleBackColor = True
        ' 
        ' btnCurso
        ' 
        btnCurso.Location = New Point(59, 227)
        btnCurso.Name = "btnCurso"
        btnCurso.Size = New Size(117, 98)
        btnCurso.TabIndex = 8
        btnCurso.Text = "CURSO"
        btnCurso.UseVisualStyleBackColor = True
        ' 
        ' btnSalir
        ' 
        btnSalir.Location = New Point(59, 495)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(117, 98)
        btnSalir.TabIndex = 10
        btnSalir.Text = "SALIR"
        btnSalir.UseVisualStyleBackColor = True
        ' 
        ' frm_Inicio
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1446, 884)
        Controls.Add(btnSalir)
        Controls.Add(Label1)
        Controls.Add(btnMatricula)
        Controls.Add(btnCurso)
        Controls.Add(btnEstudiante)
        Controls.Add(panel)
        Name = "frm_Inicio"
        Text = "frm_Inicio"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents panel As Panel
    Friend WithEvents btnMatricula As Button
    Friend WithEvents btnEstudiante As Button
    Friend WithEvents btnCurso As Button
    Friend WithEvents btnSalir As Button
End Class

