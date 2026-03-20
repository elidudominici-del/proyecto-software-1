Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class SeccionDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarSeccion(ByVal seccion As Seccion)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Secciones " &
                    "(Nombre, MateriaID, MaestroID, AulaID, PeriodoID, Capacidad, Activo) " &
                    "VALUES (@n, @mat, @mae, @au, @per, @cap, @a)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@n", seccion.Nombre)
                    cmd.Parameters.AddWithValue("@mat", seccion.MateriaID)
                    cmd.Parameters.AddWithValue("@mae", seccion.MaestroID)
                    cmd.Parameters.AddWithValue("@au", If(seccion.AulaID = 0, DBNull.Value, CObj(seccion.AulaID)))
                    cmd.Parameters.AddWithValue("@per", seccion.PeriodoID)
                    cmd.Parameters.AddWithValue("@cap", seccion.Capacidad)
                    cmd.Parameters.AddWithValue("@a", If(seccion.Activo, 1, 0))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar sección: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarSecciones() As List(Of Seccion)
        Dim lista As New List(Of Seccion)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT s.*, " &
                    "mat.Nombre AS NombreMateria, " &
                    "mae.Apellidos + ', ' + mae.Nombres AS NombreMaestro, " &
                    "a.Nombre AS NombreAula, " &
                    "p.Nombre AS NombrePeriodo " &
                    "FROM Secciones s " &
                    "INNER JOIN Materias mat ON s.MateriaID = mat.MateriaID " &
                    "INNER JOIN Maestros mae ON s.MaestroID = mae.MaestroID " &
                    "LEFT  JOIN Aulas a      ON s.AulaID    = a.AulaID " &
                    "INNER JOIN Periodos p   ON s.PeriodoID = p.PeriodoID " &
                    "ORDER BY s.Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Seccion()
                            obj.SeccionID = Convert.ToInt32(reader("SeccionID"))
                            obj.Nombre = reader("Nombre").ToString()
                            obj.MateriaID = Convert.ToInt32(reader("MateriaID"))
                            obj.NombreMateria = reader("NombreMateria").ToString()
                            obj.MaestroID = Convert.ToInt32(reader("MaestroID"))
                            obj.NombreMaestro = reader("NombreMaestro").ToString()
                            obj.AulaID = If(IsDBNull(reader("AulaID")), 0, Convert.ToInt32(reader("AulaID")))
                            obj.NombreAula = If(IsDBNull(reader("NombreAula")), "", reader("NombreAula").ToString())
                            obj.PeriodoID = Convert.ToInt32(reader("PeriodoID"))
                            obj.NombrePeriodo = reader("NombrePeriodo").ToString()
                            obj.Capacidad = Convert.ToInt32(reader("Capacidad"))
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar secciones: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Seccion
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT s.*, " &
                    "mat.Nombre AS NombreMateria, " &
                    "mae.Apellidos + ', ' + mae.Nombres AS NombreMaestro, " &
                    "a.Nombre AS NombreAula, " &
                    "p.Nombre AS NombrePeriodo " &
                    "FROM Secciones s " &
                    "INNER JOIN Materias mat ON s.MateriaID = mat.MateriaID " &
                    "INNER JOIN Maestros mae ON s.MaestroID = mae.MaestroID " &
                    "LEFT  JOIN Aulas a      ON s.AulaID    = a.AulaID " &
                    "INNER JOIN Periodos p   ON s.PeriodoID = p.PeriodoID " &
                    "WHERE s.SeccionID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Seccion()
                            obj.SeccionID = Convert.ToInt32(reader("SeccionID"))
                            obj.Nombre = reader("Nombre").ToString()
                            obj.MateriaID = Convert.ToInt32(reader("MateriaID"))
                            obj.NombreMateria = reader("NombreMateria").ToString()
                            obj.MaestroID = Convert.ToInt32(reader("MaestroID"))
                            obj.NombreMaestro = reader("NombreMaestro").ToString()
                            obj.AulaID = If(IsDBNull(reader("AulaID")), 0, Convert.ToInt32(reader("AulaID")))
                            obj.NombreAula = If(IsDBNull(reader("NombreAula")), "", reader("NombreAula").ToString())
                            obj.PeriodoID = Convert.ToInt32(reader("PeriodoID"))
                            obj.NombrePeriodo = reader("NombrePeriodo").ToString()
                            obj.Capacidad = Convert.ToInt32(reader("Capacidad"))
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener sección: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarSeccion(ByVal seccion As Seccion)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Secciones SET " &
                    "Nombre=@n, MateriaID=@mat, MaestroID=@mae, " &
                    "AulaID=@au, PeriodoID=@per, Capacidad=@cap, Activo=@a " &
                    "WHERE SeccionID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@n", seccion.Nombre)
                    cmd.Parameters.AddWithValue("@mat", seccion.MateriaID)
                    cmd.Parameters.AddWithValue("@mae", seccion.MaestroID)
                    cmd.Parameters.AddWithValue("@au", If(seccion.AulaID = 0, DBNull.Value, CObj(seccion.AulaID)))
                    cmd.Parameters.AddWithValue("@per", seccion.PeriodoID)
                    cmd.Parameters.AddWithValue("@cap", seccion.Capacidad)
                    cmd.Parameters.AddWithValue("@a", If(seccion.Activo, 1, 0))
                    cmd.Parameters.AddWithValue("@id", seccion.SeccionID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar sección: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarSeccion(ByVal idSeccion As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Secciones WHERE SeccionID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idSeccion)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar sección: " & ex.Message)
            End Try
        End Using
    End Sub

End Class