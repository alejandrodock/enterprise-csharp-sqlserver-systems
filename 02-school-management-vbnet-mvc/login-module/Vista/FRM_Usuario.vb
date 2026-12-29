Imports MODELO
Imports Controlador
Public Class FRM_Usuario
    Private dt As New DataTable
    Private Sub Componentes()
        lbl_cod.Enabled = False
        lbl_nombre.Enabled = False
        lbl_pass_usuario.Enabled = False
        txtCodigo.Enabled = False
        txtNombre.Enabled = False
        txtPasswordU.Enabled = False
        btnNuevo.Visible = True
        btnEditar.Visible = True
        btnGuardar.Visible = True
        txtBuscar.Enabled = True
        btnBuscar.Visible = True
        mostrar()
    End Sub

    Private Sub habilitar()
        error_icono.Clear()
        lbl_cod.Enabled = True
        lbl_nombre.Enabled = True
        lbl_pass_usuario.Enabled = True
        txtCodigo.Enabled = True
        txtNombre.Enabled = True
        txtPasswordU.Enabled = True
        btnNuevo.Enabled = True
        btnEditar.Enabled = True
        btnGuardar.Enabled = True
    End Sub

    Private Sub mostrar()
        Try
            datalistado.DataSource = Nothing
            Dim dts As New CUsuario
            Dim func As New BDUsuarios
            dt = func.mostrar()
            datalistado.Columns.Item("Eliminar").Visible = False
            If dt.Rows.Count <> 0 Then
                datalistado.DataSource = dt
                datalistado.ColumnHeadersVisible = True
                inexistente.Visible = False
            Else
                datalistado.DataSource = Nothing
                txtBuscar.Enabled = False
                btnBuscar.Enabled = False
                datalistado.ColumnHeadersVisible = False
                inexistente.Visible = True

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        btnGuardar.Visible = True
        btnEditar.Visible = True
        btnNuevo.Visible = True
    End Sub


    Private Sub buscar()
        Try
            Dim ds As New DataSet
            ds.Tables.Add(dt.Copy)
            Dim dv As New DataView(ds.Tables(0))

            ' Aquí necesitas verificar el valor seleccionado en cboCampo
            ' y establecer el filtro en consecuencia

            If cbocampo.Text = "Codigo" Then
                dv.RowFilter = "cod_usuario like'" & txtBuscar.Text & "%'"
            ElseIf cbocampo.Text = "Nombre" Then
                dv.RowFilter = "nom_usuario like'" & txtBuscar.Text & "%'"
            End If

            If dv.Count <> 0 Then
                inexistente.Visible = False
                datalistado.DataSource = dv
            Else
                inexistente.Visible = True
                datalistado.DataSource = Nothing
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub limpiar()
        btnGuardar.Visible = True
        btnEditar.Visible = False
        txtCodigo.Text = ""
        txtNombre.Text = ""
        txtPasswordU.Text = ""
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        error_icono.Clear()
        limpiar()
        habilitar()
        mostrar()
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        Dim result As DialogResult
        result = MessageBox.Show("¿realmente desea editar los datos del Usuario?", "Modificando registros", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
        If result = DialogResult.OK Then
            If ValidateChildren() = True And txtCodigo.Text <> "" And txtNombre.Text <> "" And txtPasswordU.Text <> "" Then
                Try
                    Dim dts As New CUsuario
                    Dim func As New BDUsuarios
                    dts.mcod_Usuario = txtCodigo.Text
                    dts.mnom_Usuario = txtNombre.Text
                    dts.mpas_Usuario = txtPasswordU.Text
                    habilitar()

                    If func.existe(dts) = True Then
                        If func.editar(dts) Then
                            MessageBox.Show("Usuario editado", "editando registro", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            mostrar()
                            limpiar()
                        Else
                            MessageBox.Show("usuario no fue editado intente de nuevo", "editando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            limpiar()
                        End If
                    Else
                        MessageBox.Show("El codigo de usuario no existe", "editando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            Else
                MessageBox.Show("Falta ingresar algunos datos", "editando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If ValidateChildren() = True And txtCodigo.Text <> "" And txtNombre.Text <> "" And txtNombre.Text <> "" Then
            Try
                Dim dts As New CUsuario
                Dim func As New BDUsuarios
                dts.mcod_Usuario = txtCodigo.Text
                dts.mnom_Usuario = txtNombre.Text
                dts.mpas_Usuario = txtPasswordU.Text
                'Dim ms As New IO.MemoryStream()
                If func.existe(dts) = False Then
                    If func.insertar(dts) Then
                        MessageBox.Show("Usuario Registrado", "Guardando registro", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        mostrar()
                        limpiar()

                    Else
                        MessageBox.Show("usuario no fue registrada intente de nuevo", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        limpiar()
                    End If
                Else
                    MessageBox.Show("El codigo del usuario ya existe", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            MessageBox.Show("Falta ingresar algunos datos", "Guardando registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim result As DialogResult
        result = MessageBox.Show("¿realmente desea eliminar los usuarios seleccionados?", "Eliminado registros", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
        If result = DialogResult.OK Then
            Try
                For Each row As DataGridViewRow In datalistado.Rows
                    Dim marcado As Boolean = Convert.ToBoolean(row.Cells("Eliminar").Value)
                    If marcado Then
                        Dim onekey As String
                        Dim vdb As New CUsuario
                        Dim func As New BDUsuarios
                        onekey = row.Cells("cod_usuario").Value
                        vdb.mcod_Usuario = onekey
                        If func.eliminar(vdb) Then
                            cbEliminar.Checked = CheckState.Unchecked
                        Else
                            MessageBox.Show("Usuario no fue eliminado", "Eliminado registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            cbEliminar.CheckState = CheckState.Unchecked
                        End If
                    End If
                Next
                Call mostrar()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            MessageBox.Show("Cancelando eliminacion de registros", "Eliminado registros", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call mostrar()
            cbEliminar.CheckState = CheckState.Unchecked
        End If
        Call limpiar()
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        If txtBuscar.Text <> "" Then
            buscar()
        Else
            MessageBox.Show("ingrese dato a buscar", "buscando", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dispose()
    End Sub

    Private Sub FRM_Usuario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Componentes()
        mostrar()
    End Sub

    Private Sub cbEliminar_CheckedChanged(sender As Object, e As EventArgs) Handles cbEliminar.CheckedChanged
        If cbEliminar.CheckState = CheckState.Checked Then
            datalistado.Columns.Item("Eliminar").Visible = True
        Else
            datalistado.Columns.Item("Eliminar").Visible = False
        End If
    End Sub

    Private Sub cbocampo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbocampo.SelectedIndexChanged
        datalistado.DataSource = Nothing
        If cbocampo.Text <> " " Then
            mostrar()
            txtBuscar.Enabled = True
            btnBuscar.Visible = True
        End If
    End Sub

    Private Sub Datalistado_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles datalistado.CellContentClick
        If e.ColumnIndex = Me.datalistado.Columns.Item("Eliminar").Index Then
            Dim chkcell As DataGridViewCheckBoxCell = Me.datalistado.Rows(e.RowIndex).Cells("Eliminar")
            chkcell.Value = Not chkcell.Value
        End If
    End Sub

    Private Sub Datalistado_DoubleClick(sender As Object, e As EventArgs) Handles datalistado.DoubleClick
    End Sub

    Private Sub Datalistado_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles datalistado.CellDoubleClick
        txtCodigo.Text = datalistado.SelectedCells.Item(1).Value
        txtNombre.Text = datalistado.SelectedCells.Item(2).Value
        txtPasswordU.Text = datalistado.SelectedCells.Item(3).Value
        btnEditar.Visible = True
        btnGuardar.Visible = False
    End Sub
End Class
