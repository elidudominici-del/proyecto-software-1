Imports System

Namespace CapaEntidades

    Public Class Aula

        ' Propiedades Mapeadas
        Public Property AulaID As Integer
        Public Property Nombre As String
        Public Property Capacidad As Integer
        Public Property Ubicacion As String
        Public Property Activo As Boolean


        ' Propiedades de Lógica de Negocio / UI
        Public ReadOnly Property DescripcionCompleta As String
            Get
                Return $"{Nombre} ({Ubicacion}) - Capacidad: {Capacidad}"
            End Get
        End Property

        Public ReadOnly Property IconoEstado As String
            Get
                Return If(Activo, "🟢 Disponible", "🔴 Inactivo")
            End Get
        End Property


        ' Constructor Vacío
        Public Sub New()
            AulaID = 0
            Nombre = ""
            Capacidad = 0
            Ubicacion = ""
            Activo = True
        End Sub


        ' Constructor Completo
        Public Sub New(aulaID As Integer, nombre As String, capacidad As Integer,
                       ubicacion As String, activo As Boolean)
            Me.AulaID = aulaID
            Me.Nombre = nombre
            Me.Capacidad = capacidad
            Me.Ubicacion = ubicacion
            Me.Activo = activo
        End Sub

        Public Overrides Function ToString() As String
            Return Nombre
        End Function

    End Class

End Namespace