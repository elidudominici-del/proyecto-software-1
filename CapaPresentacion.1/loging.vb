Imports System.Data.SqlClient

Public Class loging

    ' =====================================================================
    ' BOTÓN DE INICIO DE SESIÓN (LOGIN)
    ' =====================================================================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' 1. Validamos que no dejen las cajas vacías
        If txtuser.Text.Trim() = "" Or txtpassword.Text.Trim() = "" Then
            MessageBox.Show("Por favor, ingresa tu usuario y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Preparamos el puente de conexión a la base de datos
        Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"

        ' 3. Consulta SQL adaptada a la tabla 
        Dim consultaSQL As String = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @user AND Contrasena = @pass"

        Try
            Using conexion As New SqlConnection(cadenaConexion)
                Using comando As New SqlCommand(consultaSQL, conexion)

                    ' 4. Empaquetamos los datos de forma segura para evitar hackeos (Inyección SQL)
                    comando.Parameters.AddWithValue("@user", txtuser.Text.Trim())
                    comando.Parameters.AddWithValue("@pass", txtpassword.Text.Trim())

                    conexion.Open()

                    ' 5. Ejecutamos la consulta. Guardará un "1" si existe, o un "0" si no.
                    Dim resultado As Integer = Convert.ToInt32(comando.ExecuteScalar())

                    If resultado > 0 Then
                        ' Las credenciales son correctas
                        Dim ventanaBienvenida As New Bienvenida()
                        ventanaBienvenida.Show()
                        Me.Hide()
                    Else
                        ' Las credenciales NO coinciden
                        MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        ' Limpiamos solo la contraseña para que lo intente de nuevo rápido
                        txtpassword.Clear()
                        txtpassword.Focus()
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim ventanaRegistro As New RegistroUsuario()
        ventanaRegistro.Show()
        Me.Hide()
    End Sub
End Class