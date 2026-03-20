Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: UsuarioBLL
' Descripción: Valida las reglas de negocio del Usuario,
'              autenticación y gestión de sesión.
' ==============================================================
Public Class UsuarioBLL

    ' Variable de sesión activa (usuario logueado)
    Public Shared UsuarioActual As Usuario = Nothing

    Private dal As New UsuarioDAO()

    ' ── AUTENTICAR — Login ────────────────────────────────────
    Public Function IniciarSesion(nombreUsuario As String,
                                   contrasena As String,
                                   ByRef mensaje As String) As Boolean
        ' Regla 1: Campos obligatorios
        If String.IsNullOrWhiteSpace(nombreUsuario) Then
            mensaje = "El nombre de usuario es obligatorio."
            Return False
        End If

        If String.IsNullOrWhiteSpace(contrasena) Then
            mensaje = "La contraseña es obligatoria."
            Return False
        End If

        ' Regla 2: Longitud mínima
        If nombreUsuario.Trim().Length < 4 Then
            mensaje = "El usuario debe tener al menos 4 caracteres."
            Return False
        End If

        ' Verificar en base de datos
        Dim usuario = dal.Autenticar(nombreUsuario.Trim(), contrasena)
        If usuario Is Nothing Then
            mensaje = "Usuario o contraseña incorrectos."
            Return False
        End If

        ' Guardar sesión
        UsuarioActual = usuario
        mensaje = "Bienvenido, " & usuario.NombreUsuario & "."
        Return True
    End Function

    ' ── CERRAR SESIÓN ─────────────────────────────────────────
    Public Sub CerrarSesion()
        UsuarioActual = Nothing
    End Sub

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(u As Usuario, ByRef mensaje As String) As Boolean
        ' Regla 1: Nombre de usuario obligatorio
        If String.IsNullOrWhiteSpace(u.NombreUsuario) Then
            mensaje = "El nombre de usuario es obligatorio."
            Return False
        End If

        ' Regla 2: Longitud mínima
        If u.NombreUsuario.Length < 4 Then
            mensaje = "El usuario debe tener al menos 4 caracteres."
            Return False
        End If

        ' Regla 3: Contraseña obligatoria
        If String.IsNullOrWhiteSpace(u.Contrasena) Then
            mensaje = "La contraseña es obligatoria."
            Return False
        End If

        ' Regla 4: Contraseña mínima
        If u.Contrasena.Length < 6 Then
            mensaje = "La contraseña debe tener al menos 6 caracteres."
            Return False
        End If

        ' Regla 5: Rol válido
        If u.RolID <= 0 Then
            mensaje = "Debe seleccionar un rol."
            Return False
        End If

        ' Regla 6: Email válido si se ingresó
        If Not String.IsNullOrWhiteSpace(u.Email) Then
            If Not u.Email.Contains("@") OrElse Not u.Email.Contains(".") Then
                mensaje = "El formato del email no es válido."
                Return False
            End If
        End If

        mensaje = "Usuario registrado correctamente."
        dal.InsertarUsuario(u)
        Return True
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Function Actualizar(u As Usuario, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(u.NombreUsuario) Then
            mensaje = "El nombre de usuario es obligatorio."
            Return False
        End If

        If u.RolID <= 0 Then
            mensaje = "Debe seleccionar un rol."
            Return False
        End If

        mensaje = "Usuario actualizado correctamente."
        dal.ActualizarUsuario(u)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        ' Regla: no eliminar el usuario en sesión
        If UsuarioActual IsNot Nothing AndAlso UsuarioActual.UsuarioID = id Then
            mensaje = "No puede eliminar el usuario que está en sesión."
            Return False
        End If

        If id <= 0 Then
            mensaje = "ID de usuario no válido."
            Return False
        End If

        mensaje = "Usuario eliminado correctamente."
        dal.EliminarUsuario(id)
        Return True
    End Function

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ObtenerTodos() As List(Of Usuario)
        Return dal.ListarUsuarios()
    End Function

    ' ── VERIFICAR si es Administrador ─────────────────────────
    Public Function EsAdministrador() As Boolean
        If UsuarioActual Is Nothing Then Return False
        Return UsuarioActual.RolID = 1
    End Function

End Class