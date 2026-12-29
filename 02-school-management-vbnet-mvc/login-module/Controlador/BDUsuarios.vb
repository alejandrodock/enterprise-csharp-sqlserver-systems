Imports System.Data
Imports System.Data.SqlClient
Imports System.Reflection
Public Class BDUsuarios
    Inherits Conexion
    Dim cmd As New SqlCommand
    Public dr As SqlDataReader


    Public Function mostrar() As DataTable
        Try
            conectado()
            cmd = New SqlCommand("mostrar_usuarios")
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

    Public Function existe(ByVal dts As Modelo.CUsuario) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("verifica_usuario")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@cod_usuario", dts.mcod_usuario)
            dr = cmd.ExecuteReader
            If dr.Read Then
                Return True
            End If
            dr.Close()
            Return False
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        Finally
            desconectado()
        End Try
    End Function

    Public Function insertar(ByVal dts As MODELO.CUsuario) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("insertar_usuario")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@cod_usuario", dts.mcod_usuario)
            cmd.Parameters.AddWithValue("@nombre", dts.mnom_usuario)
            cmd.Parameters.AddWithValue("@password_usuario", dts.mpas_usuario)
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


    Public Function editar(ByVal dts As MODELO.CUsuario) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("edita_usuarios")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@cod_usuario", dts.mcod_usuario)
            cmd.Parameters.AddWithValue("@nombres", dts.mnom_usuario)
            cmd.Parameters.AddWithValue("@password_usuario", dts.mpas_usuario)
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

    Public Function eliminar(ByVal dts As MODELO.CUsuario) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("elimina_usuarios")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@cod_usuario", dts.mcod_usuario)
            If cmd.ExecuteNonQuery Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Public Function existe_password(ByVal dts As MODELO.CUsuario) As Boolean
        Try
            conectado()
            cmd = New SqlCommand("verifica_password_acceso")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@password_acceso", dts.mpas_usuario)
            dr = cmd.ExecuteReader
            If dr.Read Then

                Return True
            End If
            dr.Close()
            Return False
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        Finally
            desconectado()
        End Try
    End Function
    Public Function validar_usuario(ByVal dts As MODELO.CUsuario)
        Try
            conectado()
            cmd = New SqlCommand("validar_usuario")
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@nombre", dts.mnom_usuario)
            cmd.Parameters.AddWithValue("@password_usuario", dts.mpas_usuario)
            cmd.Connection = cn
            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            If dr.HasRows = True Then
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

