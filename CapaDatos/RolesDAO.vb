Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades
Public Class RolesDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarRol(ByVal rol As Rol)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "INSERT INTO Rol (Nombre, Descripcion) VALUES (@nom, @desc)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", rol.Nombre)
                    cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(rol.Descripcion), DBNull.Value, CObj(rol.Descripcion)))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar rol: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR TODOS ──────────────────────────────────────────
    Public Function ListarRoles() As List(Of Rol)
        Dim lista As New List(Of Rol)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "SELECT * FROM Rol ORDER BY Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Rol() With {
                                .RolID = Convert.ToInt32(reader("RolID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Descripcion = If(IsDBNull(reader("Descripcion")), "", reader("Descripcion").ToString())
                            }
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar roles: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Rol
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Rol WHERE RolID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return New Rol() With {
                                .RolID = Convert.ToInt32(reader("RolID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Descripcion = If(IsDBNull(reader("Descripcion")), "", reader("Descripcion").ToString())
                            }
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener rol: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarRol(ByVal rol As Rol)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "UPDATE Rol SET Nombre=@nom, Descripcion=@desc WHERE RolID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", rol.Nombre)
                    cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(rol.Descripcion), DBNull.Value, CObj(rol.Descripcion)))
                    cmd.Parameters.AddWithValue("@id", rol.RolID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar rol: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarRol(ByVal idRol As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Rol WHERE RolID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idRol)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar rol: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
