Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class AulaBLL

    Private dal As New AulaDAO()

    Public Function Insertar(a As Aula, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(a.Nombre) Then
            mensaje = "El nombre del aula es obligatorio."
            Return False
        End If

        ' Regla: Capacidad mínima
        If a.Capacidad <= 0 Then
            mensaje = "La capacidad del aula debe ser mayor a 0."
            Return False
        End If

        mensaje = "Aula registrada correctamente."
        dal.InsertarAula(a)
        Return True
    End Function

    Public Function Actualizar(a As Aula, ByRef mensaje As String) As Boolean
        If a.Capacidad <= 0 Then
            mensaje = "Capacidad no válida."
            Return False
        End If

        mensaje = "Aula actualizada correctamente."
        dal.ActualizarAula(a)
        Return True
    End Function

    Public Function ObtenerTodos() As List(Of Aula)
        Return dal.ListarAulas()
    End Function
End Class