Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class NotaDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarNota(ByVal nota As Nota)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Notas " &
                    "(InscripcionID, Tipo, Valor, Observacion, FechaRegistro, RegistradoPor) " &
                    "VALUES (@insc, @tipo, @val, @obs, GETDATE(), @reg)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@insc", nota.InscripcionID)
                    cmd.Parameters.AddWithValue("@tipo", nota.Tipo)
                    cmd.Parameters.AddWithValue("@val", nota.Valor)
                    cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrWhiteSpace(nota.Observacion), DBNull.Value, CObj(nota.Observacion)))
                    cmd.Parameters.AddWithValue("@reg", If(String.IsNullOrWhiteSpace(nota.RegistradoPor), DBNull.Value, CObj(nota.RegistradoPor)))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar nota: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarNotas() As List(Of Nota)
        Dim lista As New List(Of Nota)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT n.*, " &
                    "e.Apellidos + ', ' + e.Nombres AS NombreEstudiante, " &
                    "s.Nombre AS NombreSeccion " &
                    "FROM Notas n " &
                    "INNER JOIN Inscripciones i ON n.InscripcionID = i.InscripcionID " &
                    "INNER JOIN Estudiantes e   ON i.EstudianteID  = e.EstudianteID " &
                    "INNER JOIN Secciones s     ON i.SeccionID     = s.SeccionID " &
                    "ORDER BY e.Apellidos, n.FechaRegistro"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Nota()
                            obj.NotaID = Convert.ToInt32(reader("NotaID"))
                            obj.InscripcionID = Convert.ToInt32(reader("InscripcionID"))
                            obj.NombreEstudiante = reader("NombreEstudiante").ToString()
                            obj.NombreSeccion = reader("NombreSeccion").ToString()
                            obj.Tipo = reader("Tipo").ToString()
                            obj.Valor = Convert.ToDecimal(reader("Valor"))
                            obj.Observacion = If(IsDBNull(reader("Observacion")), "", reader("Observacion").ToString())
                            obj.FechaRegistro = Convert.ToDateTime(reader("FechaRegistro"))
                            obj.RegistradoPor = If(IsDBNull(reader("RegistradoPor")), "", reader("RegistradoPor").ToString())
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar notas: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Nota
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Notas WHERE NotaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Nota()
                            obj.NotaID = Convert.ToInt32(reader("NotaID"))
                            obj.InscripcionID = Convert.ToInt32(reader("InscripcionID"))
                            obj.Tipo = reader("Tipo").ToString()
                            obj.Valor = Convert.ToDecimal(reader("Valor"))
                            obj.Observacion = If(IsDBNull(reader("Observacion")), "", reader("Observacion").ToString())
                            obj.FechaRegistro = Convert.ToDateTime(reader("FechaRegistro"))
                            obj.RegistradoPor = If(IsDBNull(reader("RegistradoPor")), "", reader("RegistradoPor").ToString())
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener nota: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarNota(ByVal nota As Nota)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Notas SET Tipo=@tipo, Valor=@val, Observacion=@obs " &
                    "WHERE NotaID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@tipo", nota.Tipo)
                    cmd.Parameters.AddWithValue("@val", nota.Valor)
                    cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrWhiteSpace(nota.Observacion), DBNull.Value, CObj(nota.Observacion)))
                    cmd.Parameters.AddWithValue("@id", nota.NotaID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar nota: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarNota(ByVal idNota As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Notas WHERE NotaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idNota)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar nota: " & ex.Message)
            End Try
        End Using
    End Sub

    Public Function ObtenerPromedio(inscripcionID As Integer) As Decimal
        Throw New NotImplementedException()
    End Function

    Public Function ListarPorInscripcion(inscripcionID As Integer) As List(Of Nota)
        Throw New NotImplementedException()
    End Function
End Class