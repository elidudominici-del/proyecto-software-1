Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class AsistenciaDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarAsistencia(ByVal asistencia As Asistencia)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Asistencia " &
                    "(InscripcionID, Fecha, Estado, Observacion, HoraEntrada, Justificacion) " &
                    "VALUES (@insc, @fecha, @est, @obs, @hora, @just)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@insc", asistencia.InscripcionID)
                    cmd.Parameters.AddWithValue("@fecha", asistencia.Fecha.Date)
                    cmd.Parameters.AddWithValue("@est", asistencia.Estado)
                    cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrWhiteSpace(asistencia.Observacion), DBNull.Value, CObj(asistencia.Observacion)))
                    cmd.Parameters.AddWithValue("@hora", If(String.IsNullOrWhiteSpace(asistencia.HoraEntrada), DBNull.Value, CObj(asistencia.HoraEntrada)))
                    cmd.Parameters.AddWithValue("@just", If(String.IsNullOrWhiteSpace(asistencia.Justificacion), DBNull.Value, CObj(asistencia.Justificacion)))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar asistencia: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarAsistencias() As List(Of Asistencia)
        Dim lista As New List(Of Asistencia)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT a.*, " &
                    "e.Apellidos + ', ' + e.Nombres AS NombreEstudiante, " &
                    "s.Nombre AS NombreSeccion " &
                    "FROM Asistencia a " &
                    "INNER JOIN Inscripciones i ON a.InscripcionID = i.InscripcionID " &
                    "INNER JOIN Estudiantes e   ON i.EstudianteID  = e.EstudianteID " &
                    "INNER JOIN Secciones s     ON i.SeccionID     = s.SeccionID " &
                    "ORDER BY a.Fecha DESC, e.Apellidos"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Asistencia()
                            obj.AsistenciaID = Convert.ToInt32(reader("AsistenciaID"))
                            obj.InscripcionID = Convert.ToInt32(reader("InscripcionID"))
                            obj.NombreEstudiante = reader("NombreEstudiante").ToString()
                            obj.NombreSeccion = reader("NombreSeccion").ToString()
                            obj.Fecha = Convert.ToDateTime(reader("Fecha"))
                            obj.Estado = reader("Estado").ToString()
                            obj.Observacion = If(IsDBNull(reader("Observacion")), "", reader("Observacion").ToString())
                            obj.HoraEntrada = If(IsDBNull(reader("HoraEntrada")), "", reader("HoraEntrada").ToString())
                            obj.Justificacion = If(IsDBNull(reader("Justificacion")), "", reader("Justificacion").ToString())
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar asistencias: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Asistencia
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Asistencia WHERE AsistenciaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Asistencia()
                            obj.AsistenciaID = Convert.ToInt32(reader("AsistenciaID"))
                            obj.InscripcionID = Convert.ToInt32(reader("InscripcionID"))
                            obj.Fecha = Convert.ToDateTime(reader("Fecha"))
                            obj.Estado = reader("Estado").ToString()
                            obj.Observacion = If(IsDBNull(reader("Observacion")), "", reader("Observacion").ToString())
                            obj.HoraEntrada = If(IsDBNull(reader("HoraEntrada")), "", reader("HoraEntrada").ToString())
                            obj.Justificacion = If(IsDBNull(reader("Justificacion")), "", reader("Justificacion").ToString())
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener asistencia: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarAsistencia(ByVal asistencia As Asistencia)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Asistencia SET " &
                    "Estado=@est, Observacion=@obs, HoraEntrada=@hora, Justificacion=@just " &
                    "WHERE AsistenciaID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@est", asistencia.Estado)
                    cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrWhiteSpace(asistencia.Observacion), DBNull.Value, CObj(asistencia.Observacion)))
                    cmd.Parameters.AddWithValue("@hora", If(String.IsNullOrWhiteSpace(asistencia.HoraEntrada), DBNull.Value, CObj(asistencia.HoraEntrada)))
                    cmd.Parameters.AddWithValue("@just", If(String.IsNullOrWhiteSpace(asistencia.Justificacion), DBNull.Value, CObj(asistencia.Justificacion)))
                    cmd.Parameters.AddWithValue("@id", asistencia.AsistenciaID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar asistencia: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarAsistencia(ByVal idAsistencia As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Asistencia WHERE AsistenciaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idAsistencia)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar asistencia: " & ex.Message)
            End Try
        End Using
    End Sub

    Public Function PorcentajeAsistencia(inscripcionID As Integer) As Decimal
        Throw New NotImplementedException()
    End Function
End Class