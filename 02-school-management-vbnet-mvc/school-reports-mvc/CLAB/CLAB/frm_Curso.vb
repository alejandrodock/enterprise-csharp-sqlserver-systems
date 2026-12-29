Imports MODELO
Imports CONTROLADOR
Public Class frm_Curso
    Dim ObjE As New CCurso
    Dim metE As New BDCurso
    Private dt As New DataTable
    Private Sub muestre()
        Try
            dt = metE.mostrarCurso
            DataListado.Columns.Item("Eliminar").Visible = False
            If dt.Rows.Count <> 0 Then
                DataListado.DataSource = dt
                txtbuscar.Enabled = True
                DataListado.ColumnHeadersVisible = True
                inexistente.Visible = False
            Else
                DataListado.DataSource = Nothing
                txtbuscar.Enabled = False
                DataListado.ColumnHeadersVisible = False
                inexistente.Visible = True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        buscar()
    End Sub
    Private Sub ocultar_columnas()
        DataListado.Columns(1).Visible = False
    End Sub
    Private Sub buscar()
        Try
            Dim ds As New DataSet
            ds.Tables.Add(dt.Copy)
            Dim dv As New DataView(ds.Tables(0))
            dv.RowFilter = cbocampo.Text & " like '%" & txtbuscar.Text & "%'"
            If dv.Count <> 0 Then
                inexistente.Visible = False
                DataListado.DataSource = dv
                ocultar_columnas()
            Else
                inexistente.Visible = True
                DataListado.DataSource = Nothing
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub limpiar()
        txtCodEstudiante.Text = ""
        txtNombre.Text = ""
    End Sub
    Private Sub btnRegistrar_Click(sender As Object, e As EventArgs) Handles btnRegistrar.Click
        Try
            ObjE.codCur = txtCodEstudiante.Text
            ObjE.nombreCurso = txtNombre.Text
            If metE.registrar(ObjE) Then
                MessageBox.Show("El -- CURSO -- se registro satisfactoriamente", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                muestre()
                limpiar()
            Else
                MessageBox.Show("Error El -- Estudiante-- no fue registrado intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                muestre()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DataListado_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellClick
        txtCodEstudiante.Text = DataListado.SelectedCells.Item(1).Value
        txtNombre.Text = DataListado.SelectedCells.Item(2).Value
    End Sub
    Private Sub DataListado_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellContentClick
        If e.ColumnIndex = Me.DataListado.Columns.Item("Eliminar").Index Then
            Dim chkcell As DataGridViewCheckBoxCell = Me.DataListado.Rows(e.RowIndex).Cells("Eliminar")
            chkcell.Value = Not chkcell.Value
        End If
    End Sub
    Private Sub rbtEliminar_CheckedChanged(sender As Object, e As EventArgs) Handles rbtEliminar.CheckedChanged
        If rbtEliminar.CheckState = CheckState.Checked Then
            DataListado.Columns.Item("Eliminar").Visible = True
        Else
            DataListado.Columns.Item("Eliminar").Visible = False
        End If
    End Sub
    Private Sub frm_Estudiante_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        muestre()
    End Sub
    Private Sub txtbuscar_TextChanged(sender As Object, e As EventArgs) Handles txtbuscar.TextChanged
        buscar()
    End Sub
    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
        frm_Matricula.Visible = True
    End Sub
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Try
            ObjE.codCur = txtCodEstudiante.Text
            If metE.eliminarEstudiante(ObjE) Then
                MessageBox.Show("El -- Curso -- FUE ELIMINADO", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                muestre()
                limpiar()
            Else
                MessageBox.Show("Error El -- Curso-- no fue ELIMINADO", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                muestre()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        Try
            ObjE.codCur = txtCodEstudiante.Text
            ObjE.nombreCurso = txtNombre.Text
            If metE.editarEstudiante(ObjE) Then
                MessageBox.Show("El -- CURSO fue editado --  satisfactoriamente", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                muestre()
                limpiar()
            Else
                MessageBox.Show("Error El -- Curso -- no fue editado intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                muestre()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DataListado_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellDoubleClick
        If txtFlag.Text = "1" Then
            frm_Matricula.txtCurso.Text = DataListado.SelectedCells.Item(1).Value
            Me.Close()
            frm_Matricula.Visible = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm_reporrteCursovb.Show()


    End Sub
End Class
