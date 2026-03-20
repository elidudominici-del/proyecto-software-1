Imports System





Namespace CapaEntidades

    Public Class Estudiantes


        Public Property EstudianteID As Integer
        Public Property Matricula As String
        Public Property Nombres As String
        Public Property Apellidos As String
        Public Property FechaNacimiento As Date
        Public Property Genero As String
        Public Property Telefono As String
        Public Property Email As String
        Public Property Direccion As String
        Public Property Activo As Boolean


        Public ReadOnly Property NombreCompleto As String
            Get
                Return Nombres & " " & Apellidos
            End Get
        End Property

        Public ReadOnly Property Edad As Integer
            Get
                Dim hoy = DateTime.Today
                Dim anos = hoy.Year - FechaNacimiento.Year
                If FechaNacimiento.Date > hoy.AddYears(-anos) Then anos -= 1
                Return anos
            End Get
        End Property


        Public Sub New()
            EstudianteID = 0
            Matricula = ""
            Nombres = ""
            Apellidos = ""
            FechaNacimiento = New DateTime(2008, 1, 1)
            Genero = "M"
            Telefono = ""
            Email = ""
            Direccion = ""
            Activo = True
        End Sub


        Public Sub New(estudianteID As Integer, matricula As String,
                       nombres As String, apellidos As String,
                       fechaNacimiento As Date, genero As String,
                       telefono As String, email As String,
                       direccion As String, activo As Boolean)
            Me.EstudianteID = estudianteID
            Me.Matricula = matricula
            Me.Nombres = nombres
            Me.Apellidos = apellidos
            Me.FechaNacimiento = fechaNacimiento
            Me.Genero = genero
            Me.Telefono = telefono
            Me.Email = email
            Me.Direccion = direccion
            Me.Activo = activo
        End Sub

        Public Overrides Function ToString() As String
            Return Matricula & " - " & NombreCompleto
        End Function

    End Class

End Namespace
