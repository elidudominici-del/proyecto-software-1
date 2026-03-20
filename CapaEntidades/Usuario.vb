Imports System


Namespace CapaEntidades

    Public Class Usuario


        Public Property UsuarioID As Integer
        Public Property NombreUsuario As String
        Public Property Contrasena As String
        Public Property RolID As Integer
        Public Property NombreRol As String
        Public Property Email As String
        Public Property Activo As Boolean
        Public Property FechaCreacion As Date
        Public Property UltimoAcceso As Date


        Public ReadOnly Property EsAdministrador As Boolean
            Get
                Return RolID = 1
            End Get
        End Property


        Public Sub New()
            UsuarioID = 0
            NombreUsuario = ""
            Contrasena = ""
            RolID = 0
            NombreRol = ""
            Email = ""
            Activo = True
            FechaCreacion = Date.Now
            UltimoAcceso = Date.MinValue
        End Sub


        Public Sub New(usuarioID As Integer, nombreUsuario As String,
                       contrasena As String, rolID As Integer,
                       nombreRol As String, email As String,
                       activo As Boolean, fechaCreacion As Date,
                       ultimoAcceso As Date)
            Me.UsuarioID = usuarioID
            Me.NombreUsuario = nombreUsuario
            Me.Contrasena = contrasena
            Me.RolID = rolID
            Me.NombreRol = nombreRol
            Me.Email = email
            Me.Activo = activo
            Me.FechaCreacion = fechaCreacion
            Me.UltimoAcceso = ultimoAcceso
        End Sub

        Public Overrides Function ToString() As String
            Return NombreUsuario & " (" & NombreRol & ")"
        End Function

    End Class

End Namespace
