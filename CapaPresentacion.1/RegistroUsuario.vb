Imports System.Data.SqlClient

Public Class RegistroUsuario

    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"

    ' =====================================================================
    ' BOTÓN REGISTRAR
    ' =====================================================================
    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs) Handles btnRegistrar.Click
        ' 1. Validaciones de seguridad
        If txtNuevoUsuario.Text.Trim() = "" Or txtNuevaClave.Text.Trim() = "" Then
            MessageBox.Show("Por favor, llena todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtNuevaClave.Text.Trim() <> txtConfirmaClave.Text.Trim() Then
            MessageBox.Show("Las contraseñas no coinciden. Inténtalo de nuevo.", "Error de seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtNuevaClave.Clear()
            txtConfirmaClave.Clear()
            txtNuevaClave.Focus()
            Return
        End If

        ' 2. Guardar en la Base de Datos
        Try
            ' Asignamos RolID = 2 (Usuario normal/Profesor) y Activo = 1
            Dim consultaSQL As String = "INSERT INTO Usuarios (NombreUsuario, Contrasena, RolID, Activo, FechaCreacion) " &
                                        "VALUES (@user, @pass, 2, 1, GETDATE())"

            Using conexion As New SqlConnection(cadenaConexion)
                Using comando As New SqlCommand(consultaSQL, conexion)
                    comando.Parameters.AddWithValue("@user", txtNuevoUsuario.Text.Trim())
                    comando.Parameters.AddWithValue("@pass", txtNuevaClave.Text.Trim())

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Cuenta creada con éxito! Ahora puedes iniciar sesión.", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Lo devolvemos al Login automáticamente
            Dim ventanaLogin As New loging()
            ventanaLogin.Show()
            Me.Close()

        Catch ex As Exception
            ' Si salta el error de "Constraint", es porque el usuario ya existe (Unique Key)
            If ex.Message.Contains("UNIQUE KEY") Or ex.Message.Contains("duplicate key") Then
                MessageBox.Show("Ese nombre de usuario ya está en uso. Elige otro.", "Usuario duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                MessageBox.Show("Error al crear la cuenta: " & ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    ' =====================================================================
    ' BOTÓN VOLVER (Cancelar)
    ' =====================================================================
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles btnVolver.Click
        Dim ventanaLogin As New loging()
        ventanaLogin.Show()
        Me.Close()
    End Sub

End Class