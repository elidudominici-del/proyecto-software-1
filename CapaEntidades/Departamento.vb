Imports System

Namespace CapaEntidades

    Public Class Departamento

        ' Propiedades Mapeadas
        Public Property DepartamentoID As Integer
        Public Property Nombre As String
        Public Property Descripcion As String

        ' Constructor Vacío
        Public Sub New()
            DepartamentoID = 0
            Nombre = ""
            Descripcion = ""
        End Sub

        ' Constructor Completo
        Public Sub New(departamentoID As Integer, nombre As String, descripcion As String)
            Me.DepartamentoID = departamentoID
            Me.Nombre = nombre
            Me.Descripcion = descripcion
        End Sub

        ' Método ToString para mostrar el nombre en ComboBox o Listas
        Public Overrides Function ToString() As String
            Return Nombre
        End Function

    End Class

End Namespace