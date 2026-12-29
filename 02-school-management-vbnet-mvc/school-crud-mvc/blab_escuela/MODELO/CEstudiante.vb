Public Class CEstudiante
    Private CodEstudiante As String
    Private Nombre As String
    Private Apellido As String
    Private IdApoderado As String
    Public Property codEst As String
        Get
            Return CodEstudiante
        End Get
        Set(value As String)
            CodEstudiante = value
        End Set
    End Property
    Public Property Nom As String
        Get
            Return Nombre
        End Get
        Set(value As String)
            Nombre = value
        End Set
    End Property
    Public Property Ape As String
        Get
            Return Apellido
        End Get
        Set(value As String)
            Apellido = value
        End Set
    End Property
    Public Property idapo As String
        Get
            Return IdApoderado
        End Get
        Set(value As String)
            IdApoderado = value
        End Set
    End Property
End Class
