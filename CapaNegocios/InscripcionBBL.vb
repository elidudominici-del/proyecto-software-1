Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: InscripcionBLL
' Descripción: Valida las reglas de negocio de la Inscripcion
'              antes de enviar los datos a la capa de datos.
' ==============================================================
Public Class InscripcionBLL

    Private dal As New InscripcionDAO()

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(i As Inscripcion, ByRef mensaje As String) As Boolean
        ' Regla 1: Estudiante obligatorio
        If i.EstudianteID <= 0 Then
            mensaje = "Debe seleccionar un estudiante."
            Return False
        End If

        ' Regla 2: Sección obligatoria
        If i.SeccionID <= 0 Then
            mensaje = "Debe seleccionar una sección."
            Return False
        End If

        ' Regla 3: No inscribir dos veces al mismo estudiante en la misma sección
        If dal.ExisteDuplicado(i.EstudianteID, i.SeccionID) Then
            mensaje = "Este estudiante ya está inscrito en esa sección."
            Return False
        End If

        ' Regla 4: Estado válido
        Dim estadosValidos() As String = {"Activo", "Retirado", "Aprobado", "Reprobado"}
        Dim estadoValido As Boolean = False
        For Each est In estadosValidos
            If i.Estado = est Then estadoValido = True : Exit For
        Next
        If Not estadoValido Then
            mensaje = "El estado de la inscripción no es válido."
            Return False
        End If

        ' Regla 5: Fecha no puede ser futura
        If i.FechaInscripcion.Date > DateTime.Today Then
            mensaje = "La fecha de inscripción no puede ser futura."
            Return False
        End If

        mensaje = "Estudiante inscrito correctamente."
        dal.InsertarInscripcion(i)
        Return True
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Function Actualizar(i As Inscripcion, ByRef mensaje As String) As Boolean
        If i.InscripcionID <= 0 Then
            mensaje = "ID de inscripción no válido."
            Return False
        End If

        mensaje = "Inscripción actualizada correctamente."
        dal.ActualizarInscripcion(i)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de inscripción no válido."
            Return False
        End If
        mensaje = "Inscripción eliminada correctamente."
        dal.EliminarInscripcion(id)
        Return True
    End Function

    ' ── LISTAR todas ──────────────────────────────────────────
    Public Function ObtenerTodas() As List(Of Inscripcion)
        Return dal.ListarInscripciones()
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(id As Integer) As Inscripcion
        If id <= 0 Then Return Nothing
        Return dal.ObtenerPorID(id)
    End Function

    ' ── OBTENER POR SECCIÓN ───────────────────────────────────
    Public Function ObtenerPorSeccion(seccionID As Integer) As List(Of Inscripcion)
        If seccionID <= 0 Then Return New List(Of Inscripcion)()
        Return dal.ListarInscripciones().Where(
            Function(x) x.SeccionID = seccionID).ToList()
    End Function

    ' ── CAMBIAR ESTADO ────────────────────────────────────────
    Public Function CambiarEstado(inscripcion As Inscripcion,
                                   nuevoEstado As String,
                                   ByRef mensaje As String) As Boolean
        Dim estadosValidos() As String = {"Activo", "Retirado", "Aprobado", "Reprobado"}
        Dim valido As Boolean = False
        For Each est In estadosValidos
            If nuevoEstado = est Then valido = True : Exit For
        Next
        If Not valido Then
            mensaje = "Estado no válido."
            Return False
        End If

        inscripcion.Estado = nuevoEstado
        mensaje = "Estado actualizado a: " & nuevoEstado
        dal.ActualizarInscripcion(inscripcion)
        Return True
    End Function

End Class