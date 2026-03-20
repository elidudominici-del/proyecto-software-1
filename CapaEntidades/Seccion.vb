Imports System

Namespace CapaEntidades

    Public Class Seccion


        Public Property SeccionID As Integer
        Public Property Nombre As String
        Public Property MateriaID As Integer
        Public Property MaestroID As Integer
        Public Property AulaID As Integer
        Public Property PeriodoID As Integer
        Public Property Capacidad As Integer
        Public Property Activo As Boolean

        Public Property NombreMateria As String
        Public Property NombreMaestro As String
        Public Property NombreAula As String
        Public Property NombrePeriodo As String


        Public ReadOnly Property Descripcion As String
            Get
                Return Nombre & " — " & NombreMateria
            End Get
        End Property

        Public Sub New()
            SeccionID = 0
            Nombre = ""
            MateriaID = 0
            MaestroID = 0
            AulaID = 0
            PeriodoID = 0
            Capacidad = 30
            Activo = True
            NombreMateria = ""
            NombreMaestro = ""
            NombreAula = ""
            NombrePeriodo = ""
        End Sub


        Public Sub New(seccionID As Integer, nombre As String,
                       materiaID As Integer, nombreMateria As String,
                       maestroID As Integer, nombreMaestro As String,
                       aulaID As Integer, nombreAula As String,
                       periodoID As Integer, nombrePeriodo As String,
                       capacidad As Integer, activo As Boolean)
            Me.SeccionID = seccionID
            Me.Nombre = nombre
            Me.MateriaID = materiaID
            Me.NombreMateria = nombreMateria
            Me.MaestroID = maestroID
            Me.NombreMaestro = nombreMaestro
            Me.AulaID = aulaID
            Me.NombreAula = nombreAula
            Me.PeriodoID = periodoID
            Me.NombrePeriodo = nombrePeriodo
            Me.Capacidad = capacidad
            Me.Activo = activo
        End Sub

        Public Overrides Function ToString() As String
            Return Descripcion
        End Function

    End Class

End Namespace
