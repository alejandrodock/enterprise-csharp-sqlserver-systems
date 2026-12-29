Imports System.Data
Imports System.Data.SqlClient
Imports System.Reflection
Public Class BDCurso
    Inherits Conexion
    Dim cmd As New SqlCommand
    Public Function registrar(ByVal dts As MODELO.CCurso) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("registrarCurso")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@codCurso", dts.codCur)
                .AddWithValue("@NomCurso", dts.nombreCurso)
            End With
            If cmd.ExecuteNonQuery Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        Finally
            desconectado()
        End Try
    End Function
    Public Function mostrarCurso() As DataTable
        Try
            conectado()
            cmd = New SqlCommand("mostrarCurso")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            If cmd.ExecuteNonQuery Then
                Dim dt As New DataTable
                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
                Return dt
            Else
                Return Nothing
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing
        Finally
            desconectado()
        End Try
    End Function
    Public Function editarEstudiante(ByVal dts As MODELO.CCurso) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("editarCurso")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@codCurso", dts.codCur)
                .AddWithValue("@NomCurso", dts.nombreCurso)
            End With
            If cmd.ExecuteNonQuery Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        Finally
            desconectado()
        End Try
    End Function
    Public Function eliminarEstudiante(ByVal dts As MODELO.CCurso) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("eliminarCurso")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.Add("@codCurso", SqlDbType.NVarChar, 50).Value = dts.codCur
            If cmd.ExecuteNonQuery Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing
        Finally
            desconectado()
        End Try
    End Function

End Class

