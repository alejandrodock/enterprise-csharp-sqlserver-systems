Imports MODELO
Imports CONTROLADOR

Public Class frm_Matricula
    Dim ObjM As New CMatricula
    Dim metM As New BDMatriculacion
    Private dt As New DataTable
    Private Sub muestre()
        Try
            dt = metM.mostrarMatricula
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
    Public Sub limpiar()
        txtCodigoIns.Text = ""
        txtCurso.Text = ""
        txtEstudiante.Text = ""
        cboGestion.Text = ""
        rbtNuevo.Text = ""
    End Sub
    Private Sub ocultar_columnas()
        DataListado.Columns(1).Visible = False
    End Sub
    Private Sub btnEstudiante_Click(sender As Object, e As EventArgs) Handles btnEstudiante.Click
        frm_Estudiante.txtFlag.Text = "1"
        frm_Estudiante.Show()
        Me.Visible = False
    End Sub
    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub
    Private Sub btnCurso_Click(sender As Object, e As EventArgs) Handles btnCurso.Click
        frm_Curso.txtFlag.Text = "1"
        frm_Curso.Show()
        Me.Visible = False
    End Sub
    Private Sub frm_Inscripcion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim form As Form = CType(Me, Form) '--
        form.TopLevel = False '--
        frm_Inicio.Panel3.Controls.Add(form) '--
        form.Show() '--
        lblFecha.Text = Date.Now.Date
        lblHoraI.Text = TimeOfDay
        muestre()
    End Sub
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Try
            ObjM.codigoIns = txtCodigoIns.Text
            ObjM.codigoCur = txtCurso.Text
            ObjM.codigoEst = txtEstudiante.Text
            If rbtNuevo.Checked = True Then
                ObjM.tipoMatri = rbtNuevo.Text
            Else
                ObjM.tipoMatri = rbtAntiguo.Text
            End If
            ObjM.fech = CDate(lblFecha.Text)
            ObjM.gest = cboGestion.Text
            If metM.registrarMatricula(ObjM) Then
                MessageBox.Show("La -- Inscripcion -- se registro satisfactoriamente", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                muestre()
                limpiar()
            Else
                MessageBox.Show("Error La -- Inscripcion-- no fue registrada intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                muestre()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        limpiar()
    End Sub
    Private Sub rbtEliminar_CheckedChanged(sender As Object, e As EventArgs) Handles rbtEliminar.CheckedChanged
        If rbtEliminar.CheckState = CheckState.Checked Then
            DataListado.Columns.Item("Eliminar").Visible = True
        Else
            DataListado.Columns.Item("Eliminar").Visible = False
        End If
    End Sub
    Private Sub txtbuscar_AcceptsTabChanged(sender As Object, e As EventArgs) Handles txtbuscar.AcceptsTabChanged
        buscar()
    End Sub
    Private Sub txtEstudiante_TextChanged(sender As Object, e As EventArgs) Handles txtEstudiante.TextChanged
        'txtCodigoIns.Text = txtEstudiante.Text
    End Sub
    Private Sub txtCurso_TextChanged(sender As Object, e As EventArgs) Handles txtCurso.TextChanged
        ' txtCodigoIns.Text = Trim(txtCodigoIns.Text + txtCurso.Text)
    End Sub
    Private Sub DataListado_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellClick
        txtCodigoIns.Text = DataListado.SelectedCells.Item(1).Value
        txtCurso.Text = DataListado.SelectedCells.Item(2).Value
        txtEstudiante.Text = DataListado.SelectedCells.Item(3).Value
        If DataListado.SelectedCells.Item(4).Value = True Then
            rbtNuevo.Text = True
        Else
            rbtAntiguo.Text = True
        End If
        cboGestion.Text = DataListado.SelectedCells.Item(5).Value
    End Sub
    Private Sub DataListado_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataListado.CellContentClick
        If e.ColumnIndex = Me.DataListado.Columns.Item("Eliminar").Index Then
            Dim chkcell As DataGridViewCheckBoxCell = Me.DataListado.Rows(e.RowIndex).Cells("Eliminar")
            chkcell.Value = Not chkcell.Value
        End If
    End Sub
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Try
            ObjM.codigoIns = txtCodigoIns.Text
            If metM.eliminarMatricula(ObjM) Then
                MessageBox.Show("La -- Inscripcion -- FUE ELIMINADa", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                muestre()
                limpiar()
            Else
                MessageBox.Show("Error La -- Inscripcion-- no fue ELIMINADA", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                muestre()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        Try
            ObjM.codigoIns = txtCodigoIns.Text
            ObjM.codigoCur = txtCurso.Text
            ObjM.codigoEst = txtEstudiante.Text
            ObjM.fech = lblFecha.Text
            ObjM.gest = cboGestion.Text
            If rbtNuevo.Checked = True Then
                ObjM.tipoMatri = rbtNuevo.Text
            Else
                ObjM.tipoMatri = rbtAntiguo.Text
            End If
            If metM.editarMatricula(ObjM) Then
                MessageBox.Show("La -- Inscripcion fue editada --  satisfactoriamente", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                muestre()
                limpiar()
            Else
                MessageBox.Show("Error La -- Inscripcion -- no fue editada intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                muestre()
                limpiar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cbocampo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbocampo.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm_reporteMatricula.Show()

    End Sub
End Class

