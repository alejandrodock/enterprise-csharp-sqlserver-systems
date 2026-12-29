Imports System.Data
Imports System.Data.SqlClient
Imports System.Reflection
Public Class BDMatriculacion
    Inherits Conexion
    Dim cmd As New SqlCommand
    Public Function registrarMatricula(ByVal dts As MODELO.CMatricula) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("registrarMatricula")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@Cod_Inscripcion", dts.codigoIns)
                .AddWithValue("@cod_cur", dts.codigoCur)
                .AddWithValue("@cod_est", dts.codigoEst)
                .AddWithValue("@tipo", dts.tipoMatri)
                .AddWithValue("@gestion", dts.gest)
                .AddWithValue("@fecha", dts.fech)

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
    Public Function mostrarMatricula() As DataTable
        Try
            conectado()
            cmd = New SqlCommand("mostrarMatricula")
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
    Public Function editarMatricula(ByVal dts As MODELO.CMatricula) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("editarMatricula")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@Cod_Inscripcion", dts.codigoIns)
                .AddWithValue("@cod_cur", dts.codigoCur)
                .AddWithValue("@cod_est", dts.codigoEst)
                .AddWithValue("@tipo", dts.tipoMatri)
                .AddWithValue("@gestion", dts.gest)
                .AddWithValue("@fecha", dts.fech)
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
    Public Function eliminarMatricula(ByVal dts As MODELO.CMatricula) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("eliminarMatricula")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.Add("@Cod_Inscripcion", SqlDbType.NVarChar, 50).Value = dts.codigoIns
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

