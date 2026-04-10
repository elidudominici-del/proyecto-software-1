Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class DepartamentoBLL

    Private dal As New DepartamentoDAO()

    Public Function Insertar(d As Departamento, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(d.Nombre) Then
            mensaje = "El nombre del departamento es obligatorio."
            Return False
        End If

        mensaje = "Departamento registrado correctamente."
        dal.InsertarDepartamento(d)
        Return True
    End Function

    Public Function Actualizar(d As Departamento, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(d.Nombre) Then
            mensaje = "El nombre no puede estar vacío al actualizar."
            Return False
        End If

        mensaje = "Departamento actualizado correctamente."
        dal.ActualizarDepartamento(d)
        Return True
    End Function

    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID no válido."
            Return False
        End If
        mensaje = "Departamento eliminado."
        dal.EliminarDepartamento(id)
        Return True
    End Function

    Public Function ObtenerTodos() As List(Of Departamento)
        Return dal.ListarDepartamentos()
    End Function
End Class