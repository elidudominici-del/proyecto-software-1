Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: AsistenciaBLL
' Descripción: Valida las reglas de negocio de la Asistencia
'              y calcula estadísticas de presencia.
' ==============================================================
Public Class AsistenciaBLL

    Private dal As New AsistenciaDAO()

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(a As Asistencia, ByRef mensaje As String) As Boolean
        ' Regla 1: Inscripción obligatoria
        If a.InscripcionID <= 0 Then
            mensaje = "La inscripción no es válida."
            Return False
        End If

        ' Regla 2: Estado válido
        Dim estadosValidos() As String = {"Presente", "Ausente", "Tardanza", "Justificado"}
        Dim estadoValido As Boolean = False
        For Each est In estadosValidos
            If a.Estado = est Then estadoValido = True : Exit For
        Next
        If Not estadoValido Then
            mensaje = "El estado de asistencia no es válido."
            Return False
        End If

        ' Regla 3: Fecha no puede ser futura
        If a.Fecha.Date > DateTime.Today Then
            mensaje = "No se puede registrar asistencia para fechas futuras."
            Return False
        End If

        mensaje = "Asistencia registrada correctamente."
        dal.InsertarAsistencia(a)
        Return True
    End Function

    ' ── ACTUALIZAR con validaciones ───────────────────────────
    Public Function Actualizar(a As Asistencia, ByRef mensaje As String) As Boolean
        Dim estadosValidos() As String = {"Presente", "Ausente", "Tardanza", "Justificado"}
        Dim estadoValido As Boolean = False
        For Each est In estadosValidos
            If a.Estado = est Then estadoValido = True : Exit For
        Next
        If Not estadoValido Then
            mensaje = "El estado de asistencia no es válido."
            Return False
        End If

        mensaje = "Asistencia actualizada correctamente."
        dal.ActualizarAsistencia(a)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de asistencia no válido."
            Return False
        End If
        mensaje = "Asistencia eliminada correctamente."
        dal.EliminarAsistencia(id)
        Return True
    End Function

    ' ── LISTAR todas ──────────────────────────────────────────
    Public Function ObtenerTodas() As List(Of Asistencia)
        Return dal.ListarAsistencias()
    End Function

    ' ── CALCULAR PORCENTAJE DE ASISTENCIA ─────────────────────
    Public Function CalcularPorcentaje(inscripcionID As Integer) As Decimal
        If inscripcionID <= 0 Then Return 0
        Return dal.PorcentajeAsistencia(inscripcionID)
    End Function

    ' ── EVALUAR NIVEL DE ASISTENCIA ───────────────────────────
    Public Function EvaluarAsistencia(porcentaje As Decimal) As String
        If porcentaje >= 90 Then Return "Excelente asistencia"
        If porcentaje >= 75 Then Return "Asistencia regular"
        If porcentaje >= 60 Then Return "Asistencia baja"
        Return "En riesgo — asistencia crítica"
    End Function

    ' ── VERIFICAR si puede presentar examen ───────────────────
    ' Regla: necesita al menos 75% de asistencia
    Public Function PuedePresentarExamen(porcentaje As Decimal) As Boolean
        Return porcentaje >= 75
    End Function

End Class