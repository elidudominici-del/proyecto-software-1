Imports System

Namespace CapaEntidades

    Public Class Rol

        ' Propiedades Mapeadas
        Public Property RolID As Integer
        Public Property Nombre As String
        Public Property Descripcion As String

        ' Constructor Vacío
        Public Sub New()
            RolID = 0
            Nombre = ""
            Descripcion = ""
        End Sub

        ' Constructor Completo
        Public Sub New(rolID As Integer, nombre As String, descripcion As String)
            Me.RolID = rolID
            Me.Nombre = nombre
            Me.Descripcion = descripcion
        End Sub

        ' Método ToString para mostrar el nombre en la interfaz
        Public Overrides Function ToString() As String
            Return Nombre
        End Function

    End Class

End Namespace