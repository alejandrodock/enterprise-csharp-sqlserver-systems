
Imports MODELO
Imports CONTROLADOR
Public Class frmEstudianteApoderado
    Dim ObjA As New CApoderado
    Dim metA As New BDApoderado
    Private dt As New DataTable
    Private Sub mostrarr()
        Try
            dt = metA.mostrarApoderado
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
    Private Sub ocultar_columnas()
        DataListado.Columns(1).Visible = False
    End Sub
    Private Sub txtNombre_TextChanged(sender As Object, e As EventArgs) Handles txtNombre.TextChanged

    End Sub

    Private Sub txtIdApo_TextChanged(sender As Object, e As EventArgs) Handles txtIdApo.TextChanged

    End Sub

    Private Sub btnRegistarApo_Click(sender As Object, e As EventArgs) Handles btnRegistarApo.Click
        Try
            ObjA.idapoderado = txtIdApo.Text
            ObjA.Nom = txtNombre.Text
            ObjA.Ape = txtApellido.Text
            ObjA.tel = txtTelefono.Text
            frm_Estudiante.txtIdApo.Text = txtIdApo.Text

            If metA.registrarApoderado(ObjA) Then
                MessageBox.Show("El -- APODERADO -- se registro satisfactoriamente", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                mostrarr()
                limpiar()
            Else
                MessageBox.Show("Error El -- EL APODERADO-- no fue registrado intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mostrarr()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub frmEstudianteApoderado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mostrarr()

    End Sub

    Private Sub DataListado_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellClick
        txtIdApo.Text = DataListado.SelectedCells.Item(1).Value
        txtNombre.Text = DataListado.SelectedCells.Item(2).Value
        frm_Estudiante.txtIdApo.Text = DataListado.SelectedCells.Item(1).Value
        frm_Estudiante.txtNombreApo.Text = DataListado.SelectedCells.Item(2).Value

        txtApellido.Text = DataListado.SelectedCells.Item(3).Value
        txtTelefono.Text = DataListado.SelectedCells.Item(4).Value
    End Sub
    ' Private Sub datalistado_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellContentDoubleClick
    '    If txtflag.Text = "1" Then
    '       frm_Estudiante.txtIdApo.Text = DataListado.SelectedCells.Item(1).Value
    '      frm_Estudiante.txtNombreApo.Text = DataListado.SelectedCells.Item(2).Value
    '     Me.Close()
    'End If
    ' End Sub
    Private Sub txtNombreApo_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles txtNombre.MouseDoubleClick
        If txtFlag.Text = "1" Then
            ' frmEstudiante.txtidApo.Text = datalistado.SelectedCells.Item(1).Value
            ' frmEstudiante.txtNomApo.Text = datalistado.SelectedCells.Item(2).Value
            frm_Estudiante.txtIdApo.Text = txtIdApo.Text
            frm_Estudiante.txtNombreApo.Text = txtNombre.Text
            Me.Close()
        End If
    End Sub
    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        Try
            ObjA.idapoderado = txtIdApo.Text
            ObjA.Nom = txtNombre.Text
            ObjA.Ape = txtApellido.Text
            ObjA.tel = txtIdApo.Text
            If metA.editarApoderado(ObjA) Then
                MessageBox.Show("El -- Apoderado fue editado --  satisfactoriamente", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                mostrarr()
                limpiar()
            Else
                MessageBox.Show("Error El -- Apoderado -- no fue editado intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mostrarr()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        limpiar()
        Me.Close()

    End Sub
    Public Sub limpiar()
        txtIdApo.Text = ""
        txtNombre.Text = ""
        txtApellido.Text = ""
        txtTelefono.Text = ""
    End Sub
    Private Sub btnEliminarApo_Click(sender As Object, e As EventArgs) Handles btnEliminarApo.Click
        Try
            ObjA.idapoderado = txtIdApo.Text

            If metA.eliminarApoderado(ObjA) Then
                MessageBox.Show("El -- apoderado -- FUE ELIMINADO", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                mostrarr()
                limpiar()
            Else
                MessageBox.Show("Error El -- apoderado-- no fue ELIMINADO", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mostrarr()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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

    Private Sub txtbuscar_TextChanged(sender As Object, e As EventArgs) Handles txtbuscar.TextChanged
        buscar()
    End Sub


End Class


