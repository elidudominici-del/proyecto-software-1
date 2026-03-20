Imports System.Data

' ==============================================================
' CAPA DE ENTIDADES
' Clase: Maestro
' Descripción: Representa a un maestro/docente de la escuela.
' Atributos: 10
' ==============================================================
Namespace CapaEntidades

    Public Class Maestro


        Public Property MaestroID As Integer
        Public Property Cedula As String
        Public Property Nombres As String
        Public Property Apellidos As String
        Public Property Especialidad As String
        Public Property Telefono As String
        Public Property Email As String
        Public Property FechaIngreso As Date
        Public Property DepartamentoID As Integer
        Public Property Activo As Boolean

        Public ReadOnly Property NombreCompleto As String
            Get
                Return Apellidos & ", " & Nombres
            End Get
        End Property


        Public Sub New()
            MaestroID = 0
            Cedula = ""
            Nombres = ""
            Apellidos = ""
            Especialidad = ""
            Telefono = ""
            Email = ""
            FechaIngreso = Date.Today
            DepartamentoID = 0
            Activo = True
        End Sub


        Public Sub New(maestroID As Integer, cedula As String,
                       nombres As String, apellidos As String,
                       especialidad As String, telefono As String,
                       email As String, fechaIngreso As Date,
                       departamentoID As Integer, activo As Boolean)
            Me.MaestroID = maestroID
            Me.Cedula = cedula
            Me.Nombres = nombres
            Me.Apellidos = apellidos
            Me.Especialidad = especialidad
            Me.Telefono = telefono
            Me.Email = email
            Me.FechaIngreso = fechaIngreso
            Me.DepartamentoID = departamentoID
            Me.Activo = activo
        End Sub

        Public Overrides Function ToString() As String
            Return NombreCompleto
        End Function

    End Class

End Namespace
