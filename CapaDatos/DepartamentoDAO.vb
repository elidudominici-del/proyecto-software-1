
Imports System.Data
Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades
Public Class DepartamentoDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarDepartamento(ByVal depto As Departamento)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "INSERT INTO Departamento (Nombre, Descripcion) VALUES (@nom, @desc)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", depto.Nombre)
                    cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(depto.Descripcion), DBNull.Value, CObj(depto.Descripcion)))
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar departamento: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR TODOS ──────────────────────────────────────────
    Public Function ListarDepartamentos() As List(Of Departamento)
        Dim lista As New List(Of Departamento)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "SELECT * FROM Departamento ORDER BY Nombre"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ' Inicialización simplificada del objeto
                            Dim obj As New Departamento() With {
                                .DepartamentoID = Convert.ToInt32(reader("DepartamentoID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Descripcion = If(IsDBNull(reader("Descripcion")), "", reader("Descripcion").ToString())
                            }
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar departamentos: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Departamento
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Departamento WHERE DepartamentoID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return New Departamento() With {
                                .DepartamentoID = Convert.ToInt32(reader("DepartamentoID")),
                                .Nombre = reader("Nombre").ToString(),
                                .Descripcion = If(IsDBNull(reader("Descripcion")), "", reader("Descripcion").ToString())
                            }
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener departamento: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarDepartamento(ByVal depto As Departamento)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String = "UPDATE Departamento SET Nombre=@nom, Descripcion=@desc WHERE DepartamentoID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", depto.Nombre)
                    cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(depto.Descripcion), DBNull.Value, CObj(depto.Descripcion)))
                    cmd.Parameters.AddWithValue("@id", depto.DepartamentoID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar departamento: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarDepartamento(ByVal idDepartamento As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Departamento WHERE DepartamentoID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idDepartamento)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar departamento: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
