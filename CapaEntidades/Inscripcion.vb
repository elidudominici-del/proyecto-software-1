Imports System

Namespace CapaEntidades

    Public Class Inscripcion


        Public Property InscripcionID As Integer
        Public Property EstudianteID As Integer
        Public Property SeccionID As Integer
        Public Property FechaInscripcion As Date
        Public Property Estado As String
        Public Property PromedioFinal As Decimal


        Public Property NombreEstudiante As String
        Public Property NombreSeccion As String
        Public Property NombreMateria As String
        Public Property NombreMaestro As String


        Public ReadOnly Property EstaActivo As Boolean
            Get
                Return Estado = "Activo"
            End Get
        End Property

        Public ReadOnly Property Aprobado As Boolean
            Get
                Return PromedioFinal >= 60
            End Get
        End Property


        Public Sub New()
            InscripcionID = 0
            EstudianteID = 0
            SeccionID = 0
            FechaInscripcion = Date.Today
            Estado = "Activo"
            PromedioFinal = 0
            NombreEstudiante = ""
            NombreSeccion = ""
            NombreMateria = ""
            NombreMaestro = ""
        End Sub


        Public Sub New(inscripcionID As Integer, estudianteID As Integer,
                       nombreEstudiante As String, seccionID As Integer,
                       nombreSeccion As String, nombreMateria As String,
                       nombreMaestro As String, fechaInscripcion As Date,
                       estado As String, promedioFinal As Decimal)
            Me.InscripcionID = inscripcionID
            Me.EstudianteID = estudianteID
            Me.NombreEstudiante = nombreEstudiante
            Me.SeccionID = seccionID
            Me.NombreSeccion = nombreSeccion
            Me.NombreMateria = nombreMateria
            Me.NombreMaestro = nombreMaestro
            Me.FechaInscripcion = fechaInscripcion
            Me.Estado = estado
            Me.PromedioFinal = promedioFinal
        End Sub

        Public Overrides Function ToString() As String
            Return NombreEstudiante & " → " & NombreSeccion
        End Function

    End Class

End Namespace
