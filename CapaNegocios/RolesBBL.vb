Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class RolBLL

    Private dal As New RolesDAO()

    Public Function Insertar(r As Rol, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(r.Nombre) Then
            mensaje = "El nombre del rol es obligatorio."
            Return False
        End If

        mensaje = "Rol de usuario registrado."
        dal.InsertarRol(r)
        Return True
    End Function

    Public Function ObtenerTodos() As List(Of Rol)
        Return dal.ListarRoles()
    End Function
End Class