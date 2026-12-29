Public Class CApoderado

    Private Id_Apoderado As String
    Private Nombre As String
    Private Apellido As String
    Private Telefono As String
    Public Property idapoderado As String
        Get
            Return Id_Apoderado
        End Get
        Set(value As String)
            Id_Apoderado = value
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
    Public Property tel As String
        Get
            Return Telefono
        End Get
        Set(value As String)
            Telefono = value
        End Set
    End Property

End Class


