Public Class frm_Inicio
    Public Sub abrir_en_panel(ByVal form_hijo As Object, ByVal panel As Panel)
        panel.Controls.Clear()
        Dim form As Form = CType(form_hijo, Form)
        form.TopMost = False
        form.TopLevel = False
        form.Dock = DockStyle.Fill
        'form.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        form.BackColor = Color.DarkCyan
        panel.Controls.Add(form)
        form.Show()
    End Sub
    Private Sub btnEstudiante_Click(sender As Object, e As EventArgs) Handles btnEstudiante.Click
        abrir_en_panel(frm_Estudiante, Panel)
    End Sub
    Private Sub btnCurso_Click(sender As Object, e As EventArgs) Handles btnCurso.Click
        abrir_en_panel(frm_Curso, Panel)
    End Sub
    Private Sub btnMatricula_Click(sender As Object, e As EventArgs) Handles btnMatricula.Click
        abrir_en_panel(frm_Matricula, Panel)
        'frm_Matricula.Show()
    End Sub
    Private Sub frm_Inicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.Enabled = False
        abrir_en_panel(frm_Matricula, Panel)
        'frm_Matricula.Show()
    End Sub
    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub panel_Paint(sender As Object, e As PaintEventArgs) Handles panel.Paint

    End Sub
End Class
