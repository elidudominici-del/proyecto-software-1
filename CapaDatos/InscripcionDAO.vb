Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class InscripcionDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarInscripcion(ByVal inscripcion As Inscripcion)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Inscripciones " &
                    "(EstudianteID, SeccionID, FechaInscripcion, Estado) " &
                    "VALUES (@est, @sec, @fecha, @estado)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@est", inscripcion.EstudianteID)
                    cmd.Parameters.AddWithValue("@sec", inscripcion.SeccionID)
                    cmd.Parameters.AddWithValue("@fecha", inscripcion.FechaInscripcion.Date)
                    cmd.Parameters.AddWithValue("@estado", inscripcion.Estado)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar inscripción: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarInscripciones() As List(Of Inscripcion)
        Dim lista As New List(Of Inscripcion)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT i.*, " &
                    "e.Apellidos + ', ' + e.Nombres AS NombreEstudiante, " &
                    "s.Nombre AS NombreSeccion, " &
                    "mat.Nombre AS NombreMateria, " &
                    "mae.Apellidos + ', ' + mae.Nombres AS NombreMaestro " &
                    "FROM Inscripciones i " &
                    "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
                    "INNER JOIN Secciones s   ON i.SeccionID    = s.SeccionID " &
                    "INNER JOIN Materias mat  ON s.MateriaID    = mat.MateriaID " &
                    "INNER JOIN Maestros mae  ON s.MaestroID    = mae.MaestroID " &
                    "ORDER BY e.Apellidos, s.Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Inscripcion()
                            obj.InscripcionID = Convert.ToInt32(reader("InscripcionID"))
                            obj.EstudianteID = Convert.ToInt32(reader("EstudianteID"))
                            obj.NombreEstudiante = reader("NombreEstudiante").ToString()
                            obj.SeccionID = Convert.ToInt32(reader("SeccionID"))
                            obj.NombreSeccion = reader("NombreSeccion").ToString()
                            obj.NombreMateria = reader("NombreMateria").ToString()
                            obj.NombreMaestro = reader("NombreMaestro").ToString()
                            obj.FechaInscripcion = Convert.ToDateTime(reader("FechaInscripcion"))
                            obj.Estado = reader("Estado").ToString()
                            obj.PromedioFinal = If(IsDBNull(reader("PromedioFinal")), 0, Convert.ToDecimal(reader("PromedioFinal")))
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar inscripciones: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Inscripcion
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT i.*, " &
                    "e.Apellidos + ', ' + e.Nombres AS NombreEstudiante, " &
                    "s.Nombre AS NombreSeccion, " &
                    "mat.Nombre AS NombreMateria, " &
                    "mae.Apellidos + ', ' + mae.Nombres AS NombreMaestro " &
                    "FROM Inscripciones i " &
                    "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
                    "INNER JOIN Secciones s   ON i.SeccionID    = s.SeccionID " &
                    "INNER JOIN Materias mat  ON s.MateriaID    = mat.MateriaID " &
                    "INNER JOIN Maestros mae  ON s.MaestroID    = mae.MaestroID " &
                    "WHERE i.InscripcionID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Inscripcion()
                            obj.InscripcionID = Convert.ToInt32(reader("InscripcionID"))
                            obj.EstudianteID = Convert.ToInt32(reader("EstudianteID"))
                            obj.NombreEstudiante = reader("NombreEstudiante").ToString()
                            obj.SeccionID = Convert.ToInt32(reader("SeccionID"))
                            obj.NombreSeccion = reader("NombreSeccion").ToString()
                            obj.NombreMateria = reader("NombreMateria").ToString()
                            obj.NombreMaestro = reader("NombreMaestro").ToString()
                            obj.FechaInscripcion = Convert.ToDateTime(reader("FechaInscripcion"))
                            obj.Estado = reader("Estado").ToString()
                            obj.PromedioFinal = If(IsDBNull(reader("PromedioFinal")), 0, Convert.ToDecimal(reader("PromedioFinal")))
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener inscripción: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarInscripcion(ByVal inscripcion As Inscripcion)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Inscripciones SET Estado=@estado, PromedioFinal=@prom " &
                    "WHERE InscripcionID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@estado", inscripcion.Estado)
                    cmd.Parameters.AddWithValue("@prom", inscripcion.PromedioFinal)
                    cmd.Parameters.AddWithValue("@id", inscripcion.InscripcionID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar inscripción: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarInscripcion(ByVal idInscripcion As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                ' Primero eliminar notas y asistencia relacionadas
                Using cmd As New SqlCommand("DELETE FROM Notas WHERE InscripcionID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idInscripcion)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SqlCommand("DELETE FROM Asistencia WHERE InscripcionID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idInscripcion)
                    cmd.ExecuteNonQuery()
                End Using
                Using cmd As New SqlCommand("DELETE FROM Inscripciones WHERE InscripcionID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idInscripcion)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar inscripción: " & ex.Message)
            End Try
        End Using
    End Sub

    Public Function ExisteDuplicado(estudianteID As Integer, seccionID As Integer) As Boolean
        Throw New NotImplementedException()
    End Function
End Class