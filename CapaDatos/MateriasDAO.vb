
Imports System.Data
Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades
Public Class MateriasDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarMateria(ByVal materia As Materia)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "INSERT INTO Materia (Nombre) VALUES (@nom)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", materia.Nombre)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar materia: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR TODAS ──────────────────────────────────────────
    Public Function ListarMaterias() As List(Of Materia)
        Dim lista As New List(Of Materia)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "SELECT * FROM Materia ORDER BY Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ' Inicialización simplificada
                            Dim obj As New Materia() With {
                                .MateriaID = Convert.ToInt32(reader("MateriaID")),
                                .Nombre = reader("Nombre").ToString()
                            }
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar materias: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Materia
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Materia WHERE MateriaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return New Materia() With {
                                .MateriaID = Convert.ToInt32(reader("MateriaID")),
                                .Nombre = reader("Nombre").ToString()
                            }
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener materia: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarMateria(ByVal materia As Materia)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "UPDATE Materia SET Nombre=@nom WHERE MateriaID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", materia.Nombre)
                    cmd.Parameters.AddWithValue("@id", materia.MateriaID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar materia: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarMateria(ByVal idMateria As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Materia WHERE MateriaID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idMateria)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar materia: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
