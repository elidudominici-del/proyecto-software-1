Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class PeriodoBLL

    Private dal As New PeriodoDAO()

    Public Function Insertar(p As Periodo, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(p.Nombre) Then
            mensaje = "El nombre del periodo es obligatorio."
            Return False
        End If

        ' Regla: Fecha de fin debe ser posterior a inicio
        If p.FechaFin <= p.FechaInicio Then
            mensaje = "La fecha de fin debe ser mayor a la fecha de inicio."
            Return False
        End If

        mensaje = "Periodo escolar registrado."
        dal.InsertarPeriodo(p)
        Return True
    End Function

    Public Function ObtenerTodos() As List(Of Periodo)
        Return dal.ListarPeriodos()
    End Function
End Class