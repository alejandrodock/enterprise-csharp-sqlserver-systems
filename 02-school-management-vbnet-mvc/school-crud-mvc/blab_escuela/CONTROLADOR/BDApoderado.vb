Imports System.Data
Imports System.Data.SqlClient
Imports System.Reflection
Public Class BDApoderado
    Inherits Conexion
    Dim cmd As New SqlCommand
    Public Function registrarApoderado(ByVal dts As MODELO.CApoderado) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("RegistrarApoderado")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@Id_Apoderado", dts.idapoderado)
                .AddWithValue("@Nombre", dts.Nom)
                .AddWithValue("@Apellido", dts.Ape)
                .AddWithValue("@Telefono", dts.tel)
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
    Public Function mostrarApoderado() As DataTable
        Try
            conectado()
            cmd = New SqlCommand("mostrarApoderado")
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
    Public Function editarApoderado(ByVal dts As MODELO.CApoderado) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("editarApoderado")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            With cmd.Parameters
                .AddWithValue("@Idapoderado", dts.idapoderado)
                .AddWithValue("@Nom", dts.Nom)
                .AddWithValue("@Ape", dts.Ape)
                .AddWithValue("@Tel", dts.tel)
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
    Public Function eliminarApoderado(ByVal dts As MODELO.CApoderado) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("eliminarApoderado")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.Add("@IdApoderado", SqlDbType.NVarChar, 50).Value = dts.idapoderado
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

