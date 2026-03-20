
Imports CapaEntidades
Imports System.Data.SqlClient
Imports System.Data
Imports CapaEntidades.CapaEntidades

Namespace CapaDatos


    Public Class Conexion
        ' Aquí está tu servidor y tu base de datos GestorAcademico
        Private ReadOnly cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"

        Protected Function ObtenerConexion() As SqlConnection
            Return New SqlConnection(cadenaConexion)
        End Function
    End Class

    ' ===============================================================
    ' 2. CLASE DAO PARA ESTUDIANTES (CRUD COMPLETO)
    ' ===============================================================
    Public Class EstudiantesDAO
        Inherits Conexion

        ' --- C: CREATE (Insertar) ---
        Public Sub InsertarEstudiantes(ByVal Estudiantes As Estudiantes)
            Using conexion As SqlConnection = ObtenerConexion()
                Try
                    conexion.Open()
                    Dim query As String = "INSERT INTO Estudiante (Matricula, Nombre, Apellido,FechaNacimiento, Direccion, NombreTutor, TelefonoContacto) " &
                                          "VALUES (@Matricula, @Nombre, @FechaNac, @Dir, @Tutor, @Tel)"

                    Using comando As New SqlCommand(query, conexion)
                        comando.Parameters.AddWithValue("@Matricula", Estudiantes.Matricula)
                        comando.Parameters.AddWithValue("@Nombre", Estudiantes.Nombres)
                        comando.Parameters.AddWithValue("@FechaNac", Estudiantes.FechaNacimiento)
                        comando.Parameters.AddWithValue("@Dir", Estudiantes.Direccion)



                        comando.Parameters.AddWithValue("@Tel", Estudiantes.Telefono)

                        comando.ExecuteNonQuery()
                    End Using
                Catch ex As Exception
                    Throw New Exception("Error al insertar estudiante: " & ex.Message)
                End Try
            End Using
        End Sub

        ' --- R: READ (Leer/Listar) ---
        Public Function ListarEstudiantes() As List(Of Estudiantes)
            Dim lista As New List(Of Estudiantes)()
            Using conexion As SqlConnection = ObtenerConexion()
                Try
                    conexion.Open()
                    Dim query As String = "SELECT * FROM Estudiante"
                    Using comando As New SqlCommand(query, conexion)
                        Using reader As SqlDataReader = comando.ExecuteReader()
                            While reader.Read()
                                Dim obj As New Estudiantes()
                                obj.EstudianteID = Convert.ToInt32(reader("ID_Estudiante"))
                                obj.Matricula = reader("Matricula").ToString()
                                obj.Nombres = reader("NombreCompleto").ToString()
                                obj.FechaNacimiento = Convert.ToDateTime(reader("FechaNacimiento"))
                                obj.Direccion = If(IsDBNull(reader("Direccion")), "", reader("Direccion").ToString())
                                obj.Telefono = If(IsDBNull(reader("TelefonoContacto")), "", reader("TelefonoContacto").ToString())
                                lista.Add(obj)
                            End While
                        End Using
                    End Using
                Catch ex As Exception
                    Throw New Exception("Error al listar estudiantes: " & ex.Message)
                End Try
            End Using
            Return lista
        End Function

        ' --- U: UPDATE (Actualizar) ---
        Public Sub ActualizarEstudiante(ByVal Estudiantes As Estudiantes)
            Using conexion As SqlConnection = ObtenerConexion()
                Try
                    conexion.Open()
                    Dim query As String = "UPDATE Estudiante SET Matricula=@Matricula, NombreCompleto=@Nombre, " &
                                          "FechaNacimiento=@FechaNac, Direccion=@Dir, NombreTutor=@Tutor, TelefonoContacto=@Tel " &
                                          "WHERE ID_Estudiante=@ID"

                    Using comando As New SqlCommand(query, conexion)
                        comando.Parameters.AddWithValue("@ID", Estudiantes.EstudianteID)
                        comando.Parameters.AddWithValue("@Matricula", Estudiantes.Matricula)
                        comando.Parameters.AddWithValue("@Nombre", Estudiantes.Nombres)
                        comando.Parameters.AddWithValue("@Apellido", Estudiantes.Apellidos)
                        comando.Parameters.AddWithValue("@FechaNac", Estudiantes.FechaNacimiento)
                        comando.Parameters.AddWithValue("@Dir", Estudiantes.Direccion)
                        comando.Parameters.AddWithValue("@Tel", Estudiantes.Telefono)

                        comando.ExecuteNonQuery()
                    End Using
                Catch ex As Exception
                    Throw New Exception("Error al actualizar estudiante: " & ex.Message)
                End Try
            End Using
        End Sub

        ' --- D: DELETE (Eliminar) ---
        Public Sub EliminarEstudiante(ByVal idEstudiante As Integer)
            Using conexion As SqlConnection = ObtenerConexion()
                Try
                    conexion.Open()
                    Dim query As String = "DELETE FROM Estudiante WHERE ID_Estudiante = @ID"
                    Using comando As New SqlCommand(query, conexion)
                        comando.Parameters.AddWithValue("@ID", idEstudiante)
                        comando.ExecuteNonQuery()
                    End Using
                Catch ex As Exception
                    Throw New Exception("Error al eliminar estudiante: " & ex.Message)
                End Try
            End Using
        End Sub

        Public Function ObtenerPorID(id As Integer) As Estudiantes
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace