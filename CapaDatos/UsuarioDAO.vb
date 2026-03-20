Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class UsuarioDAO
    Inherits Conexion

    ' ── AUTENTICAR (Login) ────────────────────────────────────
    Public Function Autenticar(ByVal nombreUsuario As String,
                               ByVal contrasena As String) As Usuario
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT u.*, r.Nombre AS NombreRol " &
                    "FROM Usuarios u " &
                    "INNER JOIN Roles r ON u.RolID = r.RolID " &
                    "WHERE u.NombreUsuario = @usr " &
                    "AND u.Contrasena = @pwd " &
                    "AND u.Activo = 1"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@usr", nombreUsuario)
                    cmd.Parameters.AddWithValue("@pwd", contrasena)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Usuario()
                            obj.UsuarioID = Convert.ToInt32(reader("UsuarioID"))
                            obj.NombreUsuario = reader("NombreUsuario").ToString()
                            obj.RolID = Convert.ToInt32(reader("RolID"))
                            obj.NombreRol = reader("NombreRol").ToString()
                            obj.Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString())
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            obj.FechaCreacion = Convert.ToDateTime(reader("FechaCreacion"))
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al autenticar: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarUsuario(ByVal usuario As Usuario)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Usuarios " &
                    "(NombreUsuario, Contrasena, RolID, Email, Activo, FechaCreacion) " &
                    "VALUES (@u, @p, @r, @em, @a, GETDATE())"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@u", usuario.NombreUsuario)
                    cmd.Parameters.AddWithValue("@p", usuario.Contrasena)
                    cmd.Parameters.AddWithValue("@r", usuario.RolID)
                    cmd.Parameters.AddWithValue("@em", If(String.IsNullOrWhiteSpace(usuario.Email), DBNull.Value, CObj(usuario.Email)))
                    cmd.Parameters.AddWithValue("@a", If(usuario.Activo, 1, 0))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar usuario: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarUsuarios() As List(Of Usuario)
        Dim lista As New List(Of Usuario)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT u.*, r.Nombre AS NombreRol " &
                    "FROM Usuarios u " &
                    "INNER JOIN Roles r ON u.RolID = r.RolID " &
                    "ORDER BY u.NombreUsuario"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Usuario()
                            obj.UsuarioID = Convert.ToInt32(reader("UsuarioID"))
                            obj.NombreUsuario = reader("NombreUsuario").ToString()
                            obj.RolID = Convert.ToInt32(reader("RolID"))
                            obj.NombreRol = reader("NombreRol").ToString()
                            obj.Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString())
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            obj.FechaCreacion = Convert.ToDateTime(reader("FechaCreacion"))
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar usuarios: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Usuario
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "SELECT u.*, r.Nombre AS NombreRol " &
                    "FROM Usuarios u " &
                    "INNER JOIN Roles r ON u.RolID = r.RolID " &
                    "WHERE u.UsuarioID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Usuario()
                            obj.UsuarioID = Convert.ToInt32(reader("UsuarioID"))
                            obj.NombreUsuario = reader("NombreUsuario").ToString()
                            obj.RolID = Convert.ToInt32(reader("RolID"))
                            obj.NombreRol = reader("NombreRol").ToString()
                            obj.Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString())
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            obj.FechaCreacion = Convert.ToDateTime(reader("FechaCreacion"))
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener usuario: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarUsuario(ByVal usuario As Usuario)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Usuarios SET " &
                    "NombreUsuario=@u, RolID=@r, Email=@em, Activo=@a " &
                    "WHERE UsuarioID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@u", usuario.NombreUsuario)
                    cmd.Parameters.AddWithValue("@r", usuario.RolID)
                    cmd.Parameters.AddWithValue("@em", If(String.IsNullOrWhiteSpace(usuario.Email), DBNull.Value, CObj(usuario.Email)))
                    cmd.Parameters.AddWithValue("@a", If(usuario.Activo, 1, 0))
                    cmd.Parameters.AddWithValue("@id", usuario.UsuarioID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar usuario: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarUsuario(ByVal idUsuario As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Usuarios WHERE UsuarioID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idUsuario)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar usuario: " & ex.Message)
            End Try
        End Using
    End Sub

End Class