Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: SeccionBLL
' Descripción: Valida las reglas de negocio de la Seccion
'              antes de enviar los datos a la capa de datos.
' ==============================================================
Public Class SeccionBLL

    Private dal As New SeccionDAO()

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(s As Seccion, ByRef mensaje As String) As Boolean
        ' Regla 1: Nombre obligatorio
        If String.IsNullOrWhiteSpace(s.Nombre) Then
            mensaje = "El nombre de la sección es obligatorio."
            Return False
        End If

        ' Regla 2: Materia obligatoria
        If s.MateriaID <= 0 Then
            mensaje = "Debe seleccionar una materia."
            Return False
        End If

        ' Regla 3: Maestro obligatorio
        If s.MaestroID <= 0 Then
            mensaje = "Debe seleccionar un maestro."
            Return False
        End If

        ' Regla 4: Período obligatorio
        If s.PeriodoID <= 0 Then
            mensaje = "Debe seleccionar un período."
            Return False
        End If

        ' Regla 5: Capacidad válida
        If s.Capacidad <= 0 Then
            mensaje = "La capacidad debe ser mayor a cero."
            Return False
        End If

        If s.Capacidad > 100 Then
            mensaje = "La capacidad no puede exceder 100 estudiantes."
            Return False
        End If

        mensaje = "Sección registrada correctamente."
        dal.InsertarSeccion(s)
        Return True
    End Function

    ' ── ACTUALIZAR con validaciones ───────────────────────────
    Public Function Actualizar(s As Seccion, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(s.Nombre) Then
            mensaje = "El nombre de la sección es obligatorio."
            Return False
        End If

        If s.MateriaID <= 0 OrElse s.MaestroID <= 0 OrElse s.PeriodoID <= 0 Then
            mensaje = "Materia, maestro y período son obligatorios."
            Return False
        End If

        If s.Capacidad <= 0 Then
            mensaje = "La capacidad debe ser mayor a cero."
            Return False
        End If

        mensaje = "Sección actualizada correctamente."
        dal.ActualizarSeccion(s)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de sección no válido."
            Return False
        End If
        mensaje = "Sección eliminada correctamente."
        dal.EliminarSeccion(id)
        Return True
    End Function

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ObtenerTodos() As List(Of Seccion)
        Return dal.ListarSecciones()
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(id As Integer) As Seccion
        If id <= 0 Then Return Nothing
        Return dal.ObtenerPorID(id)
    End Function

    ' ── VERIFICAR si la sección tiene cupo disponible ─────────
    Public Function TieneCupo(seccion As Seccion, inscritos As Integer) As Boolean
        Return inscritos < seccion.Capacidad
    End Function

End Class