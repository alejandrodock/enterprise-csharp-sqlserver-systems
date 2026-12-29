Imports System.Data
Imports System.Data.SqlClient
Imports System.Reflection
Public Class BDEstudiante
    Inherits Conexion
    Dim cmd As New SqlCommand

    Public Function registrar(ByVal dts As MODELO.CEstudiante) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("registrarEstudiante")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@codEstudiante", dts.codEst)
                .AddWithValue("@Nom", dts.Nom)
                .AddWithValue("@Ape", dts.Ape)
                .AddWithValue("@IdApoderado", dts.idapo)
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
    Public Function mostrarEstudiante() As DataTable
        Try
            conectado()
            cmd = New SqlCommand("mostrarEstudiante")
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
    Public Function editarEstudiante(ByVal dts As MODELO.CEstudiante) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("editarEstudiante")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@codEstudiante", dts.codEst)
                .AddWithValue("@Nom", dts.Nom)
                .AddWithValue("@Ape", dts.Ape)
                .AddWithValue("@IdApoderado", dts.idapo)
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
    Public Function eliminarEstudiante(ByVal dts As MODELO.CEstudiante) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("eliminarEstudiante")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.Add("@codEstudiante", SqlDbType.NVarChar, 50).Value = dts.codEst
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

