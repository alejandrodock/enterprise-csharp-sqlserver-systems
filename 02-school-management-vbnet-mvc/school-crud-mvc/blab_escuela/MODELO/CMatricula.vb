Public Class CMatricula
    Private codInscripcion As String
    Private codCurso As String
    Private codEstudiante As String
    Private tipoMatricula As String
    Private gestion As String
    Private fecha As Date

    Public Property codigoCur As String
        Get
            Return codCurso
        End Get
        Set(value As String)
            codCurso = value
        End Set
    End Property
    Public Property codigoEst As String
        Get
            Return codEstudiante
        End Get
        Set(value As String)
            codEstudiante = value
        End Set
    End Property
    Public Property codigoIns As String
        Get
            Return codInscripcion
        End Get
        Set(value As String)
            codInscripcion = value
        End Set
    End Property
    Public Property tipoMatri As String
        Get
            Return tipoMatricula
        End Get
        Set(value As String)
            tipoMatricula = value
        End Set
    End Property
    Public Property gest As String
        Get
            Return gestion
        End Get
        Set(value As String)
            gestion = value
        End Set
    End Property
    Public Property fech As Date
        Get
            Return fecha
        End Get
        Set(value As Date)
            fecha = value
        End Set
    End Property
End Class

