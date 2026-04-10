
Imports System.Data
Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades
Public Class AulaDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarAula(ByVal aula As Aula)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Aula (Nombre, Capacidad, Ubicacion, Activo) " &
                    "VALUES (@nom, @cap, @ubi, @act)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", aula.Nombre)
                    ' Si la capacidad viene en 0, la mandamos así, de lo contrario el valor que tenga
                    cmd.Parameters.AddWithValue("@cap", aula.Capacidad)
                    cmd.Parameters.AddWithValue("@ubi", If(String.IsNullOrWhiteSpace(aula.Ubicacion), DBNull.Value, CObj(aula.Ubicacion)))
                    cmd.Parameters.AddWithValue("@act", aula.Activo)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar aula: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR TODAS ──────────────────────────────────────────
    Public Function ListarAulas() As List(Of Aula)
        Dim lista As New List(Of Aula)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "SELECT * FROM Aula ORDER BY Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ' Utilizamos la inicialización simplificada que sugiere Visual Studio
                            Dim obj As New Aula() With {
                                .AulaID = Convert.ToInt32(reader("AulaID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Capacidad = Convert.ToInt32(If(IsDBNull(reader("Capacidad")), 0, reader("Capacidad"))),
                                .Ubicacion = If(IsDBNull(reader("Ubicacion")), "", reader("Ubicacion").ToString()),
                                .Activo = Convert.ToBoolean(reader("Activo"))
                            }
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar aulas: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Aula
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Aula WHERE AulaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return New Aula() With {
                                .AulaID = Convert.ToInt32(reader("AulaID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Capacidad = Convert.ToInt32(If(IsDBNull(reader("Capacidad")), 0, reader("Capacidad"))),
                                .Ubicacion = If(IsDBNull(reader("Ubicacion")), "", reader("Ubicacion").ToString()),
                                .Activo = Convert.ToBoolean(reader("Activo"))
                            }
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener aula: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarAula(ByVal aula As Aula)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Aula SET " &
                    "Nombre=@nom, Capacidad=@cap, Ubicacion=@ubi, Activo=@act " &
                    "WHERE AulaID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", aula.Nombre)
                    cmd.Parameters.AddWithValue("@cap", aula.Capacidad)
                    cmd.Parameters.AddWithValue("@ubi", If(String.IsNullOrWhiteSpace(aula.Ubicacion), DBNull.Value, CObj(aula.Ubicacion)))
                    cmd.Parameters.AddWithValue("@act", aula.Activo)
                    cmd.Parameters.AddWithValue("@id", aula.AulaID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar aula: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarAula(ByVal idAula As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Aula WHERE AulaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idAula)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar aula: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── MÉTODO EXTRA: LISTAR AULAS ACTIVAS ────────────────────
    ' Muy útil a la hora de llenar un ComboBox en tu diseño para asignar secciones
    Public Function ListarAulasActivas() As List(Of Aula)
        Dim lista As New List(Of Aula)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "SELECT * FROM Aula WHERE Activo = 1 ORDER BY Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Aula() With {
                                .AulaID = Convert.ToInt32(reader("AulaID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Capacidad = Convert.ToInt32(If(IsDBNull(reader("Capacidad")), 0, reader("Capacidad"))),
                                .Ubicacion = If(IsDBNull(reader("Ubicacion")), "", reader("Ubicacion").ToString()),
                                .Activo = True
                            }
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar aulas activas: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function
End Class
