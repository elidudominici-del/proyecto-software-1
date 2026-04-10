Imports System.Data.SqlClient
Imports CapaDatos.CapaDatos
Imports CapaEntidades
Imports CapaEntidades.CapaEntidades

Public Class PeriodoDAO
    Inherits Conexion

    ' ── INSERTAR ──────────────────────────────────────────────
    Public Sub InsertarPeriodo(ByVal periodo As Periodo)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "INSERT INTO Periodo (Nombre, FechaInicio, FechaFin, Activo) " &
                    "VALUES (@nom, @fecI, @fecF, @act)"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", periodo.Nombre)
                    cmd.Parameters.AddWithValue("@fecI", periodo.FechaInicio.Date)
                    cmd.Parameters.AddWithValue("@fecF", periodo.FechaFin.Date)
                    cmd.Parameters.AddWithValue("@act", periodo.Activo)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar el periodo: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── LISTAR ────────────────────────────────────────────────
    Public Function ListarPeriodos() As List(Of Periodo)
        Dim lista As New List(Of Periodo)()
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                ' Ordenamos por fecha de inicio para que la lista tenga sentido cronológico
                Dim query As String = "SELECT * FROM Periodo ORDER BY FechaInicio DESC"
                Using cmd As New SqlCommand(query, con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim obj As New Periodo()
                            obj.PeriodoID = Convert.ToInt32(reader("PeriodoID"))
                            obj.Nombre = reader("Nombre").ToString()
                            obj.FechaInicio = Convert.ToDateTime(reader("FechaInicio"))
                            obj.FechaFin = Convert.ToDateTime(reader("FechaFin"))
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            lista.Add(obj)
                        End While
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al listar los periodos: " & ex.Message)
            End Try
        End Using
        Return lista
    End Function

    ' ── OBTENER POR ID ────────────────────────────────────────
    Public Function ObtenerPorID(ByVal id As Integer) As Periodo
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT * FROM Periodo WHERE PeriodoID = @id", con)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Periodo()
                            obj.PeriodoID = Convert.ToInt32(reader("PeriodoID"))
                            obj.Nombre = reader("Nombre").ToString()
                            obj.FechaInicio = Convert.ToDateTime(reader("FechaInicio"))
                            obj.FechaFin = Convert.ToDateTime(reader("FechaFin"))
                            obj.Activo = Convert.ToBoolean(reader("Activo"))
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener el periodo: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function

    ' ── ACTUALIZAR ────────────────────────────────────────────
    Public Sub ActualizarPeriodo(ByVal periodo As Periodo)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Dim query As String =
                    "UPDATE Periodo SET " &
                    "Nombre=@nom, FechaInicio=@fecI, FechaFin=@fecF, Activo=@act " &
                    "WHERE PeriodoID = @id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@nom", periodo.Nombre)
                    cmd.Parameters.AddWithValue("@fecI", periodo.FechaInicio.Date)
                    cmd.Parameters.AddWithValue("@fecF", periodo.FechaFin.Date)
                    cmd.Parameters.AddWithValue("@act", periodo.Activo)
                    cmd.Parameters.AddWithValue("@id", periodo.PeriodoID)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar el periodo: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── ELIMINAR ──────────────────────────────────────────────
    Public Sub EliminarPeriodo(ByVal idPeriodo As Integer)
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("DELETE FROM Periodo WHERE PeriodoID = @id", con)
                    cmd.Parameters.AddWithValue("@id", idPeriodo)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar el periodo: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ── MÉTODO ADICIONAL: OBTENER PERIODO ACTIVO ──────────────
    ' Útil para saber cuál es el trimestre o semestre vigente actualmente
    Public Function ObtenerPeriodoActivo() As Periodo
        Using con As SqlConnection = ObtenerConexion()
            Try
                con.Open()
                Using cmd As New SqlCommand("SELECT TOP 1 * FROM Periodo WHERE Activo = 1", con)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim obj As New Periodo()
                            obj.PeriodoID = Convert.ToInt32(reader("PeriodoID"))
                            obj.Nombre = reader("Nombre").ToString()
                            obj.FechaInicio = Convert.ToDateTime(reader("FechaInicio"))
                            obj.FechaFin = Convert.ToDateTime(reader("FechaFin"))
                            obj.Activo = True
                            Return obj
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener el periodo activo: " & ex.Message)
            End Try
        End Using
        Return Nothing
    End Function
End Class
