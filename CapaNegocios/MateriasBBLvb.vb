Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class MateriaBLL

    Private dal As New MateriasDAO()

    Public Function Insertar(m As Materia, ByRef mensaje As String) As Boolean
        ' Regla: Nombre y Código obligatorios
        If String.IsNullOrWhiteSpace(m.Nombre) Then
            mensaje = "El nombre de la materia es obligatorio."
            Return False
        End If

        If String.IsNullOrWhiteSpace(m.Codigo) Then
            mensaje = "El código de la materia (ej. MAT101) es obligatorio."
            Return False
        End If

        ' Regla: Créditos deben ser positivos
        If m.Creditos <= 0 Then
            mensaje = "La materia debe tener al menos 1 crédito."
            Return False
        End If

        mensaje = "Materia registrada correctamente."
        dal.InsertarMateria(m)
        Return True
    End Function

    Public Function Actualizar(m As Materia, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(m.Nombre) OrElse String.IsNullOrWhiteSpace(m.Codigo) Then
            mensaje = "El nombre y el código son obligatorios para actualizar."
            Return False
        End If

        mensaje = "Materia actualizada correctamente."
        dal.ActualizarMateria(m)
        Return True
    End Function

    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de materia no válido."
            Return False
        End If
        mensaje = "Materia eliminada correctamente."
        dal.EliminarMateria(id)
        Return True
    End Function

    Public Function ObtenerTodos() As List(Of Materia)
        Return dal.ListarMaterias()
    End Function
End Class