Imports CapaDatos
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

' ==============================================================
' CAPA DE NEGOCIO
' Clase: EstudianteBLL
' Descripción: Valida las reglas de negocio del Estudiante
'              antes de enviar los datos a la capa de datos.
' ==============================================================
Public Class EstudianteBLL

    Private dal As New EstudiantesDAO()

    ' ── INSERTAR con validaciones ─────────────────────────────
    Public Function Insertar(e As Estudiantes, ByRef mensaje As String) As Boolean
        ' Regla 1: Nombres y apellidos obligatorios
        If String.IsNullOrWhiteSpace(e.Nombres) OrElse String.IsNullOrWhiteSpace(e.Apellidos) Then
            mensaje = "Los nombres y apellidos son obligatorios."
            Return False
        End If

        ' Regla 2: Nombres solo letras y espacios
        For Each c As Char In e.Nombres.Replace(" ", "")
            If Not Char.IsLetter(c) Then
                mensaje = "Los nombres solo pueden contener letras."
                Return False
            End If
        Next

        ' Regla 3: Email válido si fue ingresado
        If Not String.IsNullOrWhiteSpace(e.Email) Then
            If Not e.Email.Contains("@") OrElse Not e.Email.Contains(".") Then
                mensaje = "El formato del email no es válido."
                Return False
            End If
        End If

        ' Regla 4: Fecha de nacimiento razonable
        Dim edad As Integer = DateTime.Today.Year - e.FechaNacimiento.Year
        If edad < 5 OrElse edad > 30 Then
            mensaje = "La fecha de nacimiento no es válida (edad entre 5 y 30 años)."
            Return False
        End If

        ' Regla 5: Género válido
        If Not String.IsNullOrWhiteSpace(e.Genero) Then
            If e.Genero <> "M" AndAlso e.Genero <> "F" Then
                mensaje = "El género debe ser M o F."
                Return False
            End If
        End If

        mensaje = "Estudiante registrado correctamente."
        dal.InsertarEstudiantes(e)
        Return True
    End Function

    ' ── ACTUALIZAR con validaciones ───────────────────────────
    Public Function Actualizar(e As Estudiantes, ByRef mensaje As String) As Boolean
        If String.IsNullOrWhiteSpace(e.Nombres) OrElse String.IsNullOrWhiteSpace(e.Apellidos) Then
            mensaje = "Los nombres y apellidos son obligatorios."
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(e.Email) Then
            If Not e.Email.Contains("@") OrElse Not e.Email.Contains(".") Then
                mensaje = "El formato del email no es válido."
                Return False
            End If
        End If

        mensaje = "Estudiante actualizado correctamente."
        dal.ActualizarEstudiante(e)
        Return True
    End Function

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Function Eliminar(id As Integer, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "ID de estudiante no válido."
            Return False
        End If
        mensaje = "Estudiante eliminado correctamente."
        dal.EliminarEstudiante(id)
        Return True
    End Function

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ObtenerTodos() As List(Of Estudiantes)
        Return dal.ListarEstudiantes()
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(id As Integer) As Estudiantes
        If id <= 0 Then Return Nothing
        Return dal.ObtenerPorID(id)
    End Function

    ' ── CALCULAR EDAD ─────────────────────────────────────────
    Public Function CalcularEdad(fechaNacimiento As Date) As Integer
        Dim edad As Integer = Date.Today.Year - fechaNacimiento.Year
        If fechaNacimiento.Date > Date.Today.AddYears(-edad) Then edad -= 1
        Return edad
    End Function

End Class