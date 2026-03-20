Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class MaestroDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarMaestro(ByVal maestro As Maestro)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Maestros " &
                    "(Cedula, Nombres, Apellidos, Especialidad, " &
                    " Telefono, Email, FechaIngreso, DepartamentoID, Activo) " &
                    "VALUES (@ced, @n, @ap, @esp, @t, @em, @fi, @dep, @a)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@ced", If(String.IsNullOrWhiteSpace(maestro.Cedula), DBNull.Value, CObj(maestro.Cedula)))
                    cmd.Parameters.AddWithValue("@n", maestro.Nombres)
                    cmd.Parameters.AddWithValue("@ap", maestro.Apellidos)
                    cmd.Parameters.AddWithValue("@esp", If(String.IsNullOrWhiteSpace(maestro.Especialidad), DBNull.Value, CObj(maestro.Especialidad)))
                    cmd.Parameters.AddWithValue("@t", If(String.IsNullOrWhiteSpace(maestro.Telefono), DBNull.Value, CObj(maestro.Telefono)))
                    cmd.Parameters.AddWithValue("@em", If(String.IsNullOrWhiteSpace(maestro.Email), DBNull.Value, CObj(maestro.Email)))
                    cmd.Parameters.AddWithValue("@fi", maestro.FechaIngreso.Date)
                    cmd.Parameters.AddWithValue("@dep", If(maestro.DepartamentoID = 0, DBNull.Value, CObj(maestro.DepartamentoID)))
                    cmd.Parameters.AddWithValue("@a", If(maestro.Activo, 1, 0))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar maestro: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarMaestros() As List(Of Maestro)
        Dim lista As New List(Of Maestro)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "SELECT * FROM Maestros ORDER BY Apellidos, Nombres"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Maestro()
                            obj.MaestroID = Convert.ToInt32(reader("MaestroID"))
                            obj.Cedula = If(IsDBNull(reader("Cedula")), "", reader("Cedula").ToString())
                            obj.Nombres = reader("Nombres").ToString()
                            obj.Apellidos = reader("Apellidos").ToString()
                            obj.Especialidad = If(IsDBNull(reader("Especialidad")), "", reader("Especialidad").ToString())
                            obj.Telefono = If(IsDBNull(reader("Telefono")), "", reader("Telefono").ToString())
                            obj.Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString())
                            obj.FechaIngreso = If(IsDBNull(reader("FechaIngreso")), DateTime.Today, Convert.ToDateTime(reader("FechaIngreso")))
                            obj.DepartamentoID = If(IsDBNull(reader("DepartamentoID")), 0, Convert.ToInt32(reader("DepartamentoID")))
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar maestros: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Maestro
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Maestros WHERE MaestroID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Maestro()
                            obj.MaestroID = Convert.ToInt32(reader("MaestroID"))
                            obj.Cedula = If(IsDBNull(reader("Cedula")), "", reader("Cedula").ToString())
                            obj.Nombres = reader("Nombres").ToString()
                            obj.Apellidos = reader("Apellidos").ToString()
                            obj.Especialidad = If(IsDBNull(reader("Especialidad")), "", reader("Especialidad").ToString())
                            obj.Telefono = If(IsDBNull(reader("Telefono")), "", reader("Telefono").ToString())
                            obj.Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString())
                            obj.FechaIngreso = If(IsDBNull(reader("FechaIngreso")), DateTime.Today, Convert.ToDateTime(reader("FechaIngreso")))
                            obj.DepartamentoID = If(IsDBNull(reader("DepartamentoID")), 0, Convert.ToInt32(reader("DepartamentoID")))
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener maestro: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarMaestro(ByVal maestro As Maestro)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Maestros SET " &
                    "Cedula=@ced, Nombres=@n, Apellidos=@ap, Especialidad=@esp, " &
                    "Telefono=@t, Email=@em, FechaIngreso=@fi, DepartamentoID=@dep, Activo=@a " &
                    "WHERE MaestroID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@ced", If(String.IsNullOrWhiteSpace(maestro.Cedula), DBNull.Value, CObj(maestro.Cedula)))
                    cmd.Parameters.AddWithValue("@n", maestro.Nombres)
                    cmd.Parameters.AddWithValue("@ap", maestro.Apellidos)
                    cmd.Parameters.AddWithValue("@esp", If(String.IsNullOrWhiteSpace(maestro.Especialidad), DBNull.Value, CObj(maestro.Especialidad)))
                    cmd.Parameters.AddWithValue("@t", If(String.IsNullOrWhiteSpace(maestro.Telefono), DBNull.Value, CObj(maestro.Telefono)))
                    cmd.Parameters.AddWithValue("@em", If(String.IsNullOrWhiteSpace(maestro.Email), DBNull.Value, CObj(maestro.Email)))
                    cmd.Parameters.AddWithValue("@fi", maestro.FechaIngreso.Date)
                    cmd.Parameters.AddWithValue("@dep", If(maestro.DepartamentoID = 0, DBNull.Value, CObj(maestro.DepartamentoID)))
                    cmd.Parameters.AddWithValue("@a", If(maestro.Activo, 1, 0))
                    cmd.Parameters.AddWithValue("@id", maestro.MaestroID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar maestro: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarMaestro(ByVal idMaestro As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Maestros WHERE MaestroID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idMaestro)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar maestro: " & ex.Message)
            End Try
        End Using
    End Sub

End Class