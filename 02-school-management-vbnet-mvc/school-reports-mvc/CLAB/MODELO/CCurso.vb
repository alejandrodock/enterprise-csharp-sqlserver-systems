Public Class CCurso
    Private codigo_Curso As String
    Private Nombre As String
    Public Property codCur As String
        Get
            Return codigo_Curso
        End Get
        Set(value As String)
            codigo_Curso = value
        End Set
    End Property
    Public Property nombreCurso As String
        Get
            Return Nombre
        End Get
        Set(value As String)
            Nombre = value
        End Set
    End Property
End Class



