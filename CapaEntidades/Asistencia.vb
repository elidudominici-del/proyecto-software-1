Imports System

Namespace CapaEntidades

    Public Class Asistencia


        Public Property AsistenciaID As Integer
        Public Property InscripcionID As Integer
        Public Property Fecha As Date
        Public Property Estado As String
        Public Property Observacion As String
        Public Property HoraEntrada As String
        Public Property Justificacion As String


        Public Property NombreEstudiante As String
        Public Property NombreSeccion As String


        Public ReadOnly Property EsPresente As Boolean
            Get
                Return Estado = "Presente"
            End Get
        End Property

        Public ReadOnly Property IconoEstado As String
            Get
                Select Case Estado
                    Case "Presente" : Return "✔ Presente"
                    Case "Ausente" : Return "✘ Ausente"
                    Case "Tardanza" : Return "⏰ Tardanza"
                    Case "Justificado" : Return "📋 Justificado"
                    Case Else : Return Estado
                End Select
            End Get
        End Property


        Public Sub New()
            AsistenciaID = 0
            InscripcionID = 0
            Fecha = DateTime.Today
            Estado = "Presente"
            Observacion = ""
            HoraEntrada = ""
            Justificacion = ""
            NombreEstudiante = ""
            NombreSeccion = ""
        End Sub


        Public Sub New(asistenciaID As Integer, inscripcionID As Integer,
                       nombreEstudiante As String, nombreSeccion As String,
                       fecha As Date, estado As String,
                       observacion As String, horaEntrada As String,
                       justificacion As String)
            Me.AsistenciaID = asistenciaID
            Me.InscripcionID = inscripcionID
            Me.NombreEstudiante = nombreEstudiante
            Me.NombreSeccion = nombreSeccion
            Me.Fecha = fecha
            Me.Estado = estado
            Me.Observacion = observacion
            Me.HoraEntrada = horaEntrada
            Me.Justificacion = justificacion
        End Sub

        Public Overrides Function ToString() As String
            Return NombreEstudiante & " | " & Fecha.ToString("dd/MM/yyyy") & " | " & IconoEstado
        End Function

    End Class

End Namespace
