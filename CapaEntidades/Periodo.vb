Imports System

Namespace CapaEntidades

    Public Class Periodo

        ' Propiedades Mapeadas de la BD
        Public Property PeriodoID As Integer
        Public Property Nombre As String
        Public Property FechaInicio As Date
        Public Property FechaFin As Date
        Public Property Activo As Boolean

        ' Propiedades de Lógica de Negocio / UI
        Public ReadOnly Property EstaVigente As Boolean
            Get
                ' Comprueba si el día de hoy está dentro del rango del periodo
                Return Date.Today >= FechaInicio AndAlso Date.Today <= FechaFin
            End Get
        End Property

        Public ReadOnly Property DescripcionEstado As String
            Get
                Return If(Activo, "🟢 Activo", "🔴 Inactivo")
            End Get
        End Property


        ' Constructor Vacío
        Public Sub New()
            PeriodoID = 0
            Nombre = ""
            FechaInicio = Date.Today
            FechaFin = Date.Today
            Activo = False
        End Sub


        ' Constructor Completo
        Public Sub New(periodoID As Integer, nombre As String,
                       fechaInicio As Date, fechaFin As Date, activo As Boolean)
            Me.PeriodoID = periodoID
            Me.Nombre = nombre
            Me.FechaInicio = fechaInicio
            Me.FechaFin = fechaFin
            Me.Activo = activo
        End Sub

        Public Overrides Function ToString() As String
            Return Nombre
        End Function

    End Class

End Namespace