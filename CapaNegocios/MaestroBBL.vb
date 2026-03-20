Imports CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: MaestroBLL
' Descripción: Valida las reglas de negocio del Maestro
'              antes de enviar los datos a la capa de datos.
' ==============================================================
Public Class MaestroBLL

    Private dal As New MaestroDAO()

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(m As Maestro, ByRef mensaje As String) As Boolean
        ' Regla 1: Nombres y apellidos obligatorios
        If String.IsNullOrWhiteSpace(m.Nombres) OrElse String.IsNullOrWhiteSpace(m.Apellidos) Then
            mensaje = "Los nombres y apellidos del maestro son obligatorios."
            Return False
        End If

        ' Regla 2: Email válido si fue ingresado
        If Not String.IsNullOrWhiteSpace(m.Email) Then
            If Not m.Email.Contains("@") OrElse Not m.Email.Contains(".") Then
                mensaje = "El formato del email no es válido."
                Return False
            End If
        End If

        ' Regla 3: Fecha de ingreso no puede ser futura
        If m.FechaIngreso.Date > DateTime.Today Then
            mensaje = "La fecha de ingreso no puede ser una fecha futura."
            Return False
        End If

        ' Regla 4: Especialidad obligatoria
        If String.IsNullOrWhiteSpace(m.Especialidad) Then
            mensaje = "La especialidad del maestro es obligatoria."
            Return False
        End If

        mensaje = "Maestro registrado correctamente."
        dal.InsertarMaestro(m)
        Return True
    End Function

    ' ── ACTUALIZAR con validaciones ───────────────────────────
    Public Function Actualizar(m As Maestro, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(m.Nombres) OrElse String.IsNullOrWhiteSpace(m.Apellidos) Then
            mensaje = "Los nombres y apellidos son obligatorios."
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(m.Email) Then
            If Not m.Email.Contains("@") Then
                mensaje = "El formato del email no es válido."
                Return False
            End If
        End If

        If m.FechaIngreso.Date > DateTime.Today Then
            mensaje = "La fecha de ingreso no puede ser futura."
            Return False
        End If

        mensaje = "Maestro actualizado correctamente."
        dal.ActualizarMaestro(m)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de maestro no válido."
            Return False
        End If
        mensaje = "Maestro eliminado correctamente."
        dal.EliminarMaestro(id)
        Return True
    End Function

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ObtenerTodos() As List(Of Maestro)
        Return dal.ListarMaestros()
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(id As Integer) As Maestro
        If id <= 0 Then Return Nothing
        Return dal.ObtenerPorID(id)
    End Function

    ' ── CALCULAR AÑOS DE SERVICIO ─────────────────────────────
    Public Function CalcularAnosServicio(fechaIngreso As DateTime) As Integer
        Return DateTime.Today.Year - fechaIngreso.Year
    End Function

End Class