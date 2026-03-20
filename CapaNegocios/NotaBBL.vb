Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: NotaBLL
' Descripción: Valida las reglas de negocio de la Nota
'              y aplica lógica de calificaciones.
' ==============================================================
Public Class NotaBLL

    Private dal As New NotaDAO()

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(n As Nota, ByRef mensaje As String) As Boolean
        ' Regla 1: Inscripción obligatoria
        If n.InscripcionID <= 0 Then
            mensaje = "Debe seleccionar un estudiante y sección."
            Return False
        End If

        ' Regla 2: Tipo obligatorio
        If String.IsNullOrWhiteSpace(n.Tipo) Then
            mensaje = "El tipo de evaluación es obligatorio."
            Return False
        End If

        ' Regla 3: Valor entre 0 y 100
        If n.Valor < 0 OrElse n.Valor > 100 Then
            mensaje = "La nota debe estar entre 0 y 100."
            Return False
        End If

        mensaje = "Nota registrada correctamente."
        dal.InsertarNota(n)
        Return True
    End Function

    ' ── ACTUALIZAR con validaciones ───────────────────────────
    Public Function Actualizar(n As Nota, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(n.Tipo) Then
            mensaje = "El tipo de evaluación es obligatorio."
            Return False
        End If

        If n.Valor < 0 OrElse n.Valor > 100 Then
            mensaje = "La nota debe estar entre 0 y 100."
            Return False
        End If

        mensaje = "Nota actualizada correctamente."
        dal.ActualizarNota(n)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de nota no válido."
            Return False
        End If
        mensaje = "Nota eliminada correctamente."
        dal.EliminarNota(id)
        Return True
    End Function

    ' ── LISTAR todas ──────────────────────────────────────────
    Public Function ObtenerTodas() As List(Of Nota)
        Return dal.ListarNotas()
    End Function

    ' ── LISTAR por inscripción ────────────────────────────────
    Public Function ObtenerPorInscripcion(inscripcionID As Integer) As List(Of Nota)
        If inscripcionID <= 0 Then Return New List(Of Nota)()
        Return dal.ListarPorInscripcion(inscripcionID)
    End Function

    ' ── CALCULAR PROMEDIO ─────────────────────────────────────
    Public Function ObtenerPromedio(inscripcionID As Integer) As Decimal
        If inscripcionID <= 0 Then Return 0
        Return dal.ObtenerPromedio(inscripcionID)
    End Function

    ' ── OBTENER CALIFICACIÓN EN LETRA ─────────────────────────
    Public Function ObtenerCalificacion(promedio As Decimal) As String
        If promedio >= 90 Then Return "A  —  Excelente"
        If promedio >= 80 Then Return "B  —  Muy Bueno"
        If promedio >= 70 Then Return "C  —  Bueno"
        If promedio >= 60 Then Return "D  —  Aprobado"
        Return "F  —  Reprobado"
    End Function

    ' ── VERIFICAR si aprobó ───────────────────────────────────
    Public Function EstaAprobado(promedio As Decimal) As Boolean
        Return promedio >= 60
    End Function

End Class