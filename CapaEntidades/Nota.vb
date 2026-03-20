Imports System

Namespace CapaEntidades

    Public Class Nota


        Public Property NotaID As Integer
        Public Property InscripcionID As Integer
        Public Property Tipo As String
        Public Property Valor As Decimal
        Public Property Observacion As String
        Public Property FechaRegistro As Date
        Public Property RegistradoPor As String


        Public Property NombreEstudiante As String
        Public Property NombreSeccion As String


        Public ReadOnly Property Aprobado As Boolean
            Get
                Return Valor >= 60
            End Get
        End Property

        Public ReadOnly Property Calificacion As String
            Get
                If Valor >= 90 Then Return "A - Excelente"
                If Valor >= 80 Then Return "B - Muy Bueno"
                If Valor >= 70 Then Return "C - Bueno"
                If Valor >= 60 Then Return "D - Aprobado"
                Return "F - Reprobado"
            End Get
        End Property


        Public Sub New()
            NotaID = 0
            InscripcionID = 0
            Tipo = ""
            Valor = 0
            Observacion = ""
            FechaRegistro = Date.Now
            RegistradoPor = ""
            NombreEstudiante = ""
            NombreSeccion = ""
        End Sub


        Public Sub New(notaID As Integer, inscripcionID As Integer,
                       nombreEstudiante As String, nombreSeccion As String,
                       tipo As String, valor As Decimal,
                       observacion As String, fechaRegistro As Date,
                       registradoPor As String)
            Me.NotaID = notaID
            Me.InscripcionID = inscripcionID
            Me.NombreEstudiante = nombreEstudiante
            Me.NombreSeccion = nombreSeccion
            Me.Tipo = tipo
            Me.Valor = valor
            Me.Observacion = observacion
            Me.FechaRegistro = fechaRegistro
            Me.RegistradoPor = registradoPor
        End Sub

        Public Overrides Function ToString() As String
            Return NombreEstudiante & " | " & Tipo & ": " & Valor.ToString("F2")
        End Function

    End Class

End Namespace
