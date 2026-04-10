Imports System

Namespace CapaEntidades

    Public Class Materia

        ' Propiedades Mapeadas
        Public Property MateriaID As Integer
        Public Property Nombre As String
        Public Property Codigo As String
        Public Property Creditos As Integer
        Public Property DepartamentoID As Integer

        ' Propiedades de Apoyo (JOINs)
        Public Property NombreDepartamento As String

        ' Constructor Vacío
        Public Sub New()
            MateriaID = 0
            Nombre = ""
            Codigo = ""
            Creditos = 0
            DepartamentoID = 0
            NombreDepartamento = ""
        End Sub

        ' Constructor Completo
        Public Sub New(materiaID As Integer, nombre As String, codigo As String,
                       creditos As Integer, departamentoID As Integer, nombreDepartamento As String)
            Me.MateriaID = materiaID
            Me.Nombre = nombre
            Me.Codigo = codigo
            Me.Creditos = creditos
            Me.DepartamentoID = departamentoID
            Me.NombreDepartamento = nombreDepartamento
        End Sub

        ' Mostrará algo como "MAT101 - Matemáticas I" en tus ComboBox
        Public Overrides Function ToString() As String
            Return Codigo & " - " & Nombre
        End Function

    End Class

End Namespace