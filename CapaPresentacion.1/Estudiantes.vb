Imports System.Data.SqlClient

Public Class Estudiantes

    ' =====================================================================
    ' CONFIGURACIÓN PRINCIPAL
    ' =====================================================================
    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idEstudianteSeleccionado As Integer = -1 ' Memoria para saber a quién editamos

    ' =====================================================================
    ' 1. CARGA AUTOMÁTICA DEL GRID
    ' =====================================================================
    Private Sub ActualizarGridEstudiantes()
        Dim consultaSQL As String = "SELECT EstudianteID, Nombres, Apellidos, Edad, Genero FROM Estudiantes"

        Try
            Using conexion As New SqlConnection(cadenaConexion)
                Dim adaptador As New SqlDataAdapter(consultaSQL, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)

                ' Configuramos el Grid para que se llene solo
                DgbRegistroEstudiantes.AutoGenerateColumns = True
                DgbRegistroEstudiantes.DataSource = tabla

                ' Mejoras visuales y de usabilidad del Grid
                DgbRegistroEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                DgbRegistroEstudiantes.ReadOnly = True
                DgbRegistroEstudiantes.AllowUserToAddRows = False

                ' Ocultamos el ID 
                If DgbRegistroEstudiantes.Columns.Contains("EstudianteID") Then
                    DgbRegistroEstudiantes.Columns("EstudianteID").Visible = False
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar la base de datos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' 2. SELECCIÓN DESDE EL GRID (Rellenar cajas y controlar botones)
    ' =====================================================================
    Private Sub DgbRegistroEstudiantes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgbRegistroEstudiantes.CellClick
        ' Evitamos errores si hacen clic en los títulos de las columnas
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgbRegistroEstudiantes.Rows(e.RowIndex)

            Try
                ' 1. Capturamos el ID oculto
                idEstudianteSeleccionado = Convert.ToInt32(fila.Cells("EstudianteID").Value)

                ' 2. Pasamos los textos a las cajas
                TbxNombres.Text = fila.Cells("Nombres").Value.ToString()
                TbxApellidos.Text = fila.Cells("Apellidos").Value.ToString()

                ' Protegemos la edad por si alguien no la registró
                TbxEdad.Text = If(IsDBNull(fila.Cells("Edad").Value), "", fila.Cells("Edad").Value.ToString())

                ' 3. Evaluamos el Género para los RadioButtons
                If Not IsDBNull(fila.Cells("Genero").Value) Then
                    Dim gen As String = fila.Cells("Genero").Value.ToString().ToUpper()
                    RbtM.Checked = (gen = "M")
                    RbtF.Checked = (gen = "F")
                Else
                    RbtM.Checked = False
                    RbtF.Checked = False
                End If

                ' 4. Bloqueamos Agregar y activamos Actualizar/Eliminar
                BtnAgregar.Enabled = False
                BtnActualizar.Enabled = True
                BtnEliminar.Enabled = True

            Catch ex As Exception
                MessageBox.Show("Error al seleccionar: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' 3. BOTONES CRUD (Crear, Actualizar, Eliminar)
    ' =====================================================================

    Private Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        If TbxNombres.Text.Trim() = "" Or TbxApellidos.Text.Trim() = "" Then
            MessageBox.Show("Nombres y Apellidos son obligatorios.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim gen As String = If(RbtM.Checked, "M", If(RbtF.Checked, "F", ""))


            Dim sql As String = "INSERT INTO Estudiantes (Nombres, Apellidos, Edad, Genero, Activo) VALUES (@nom, @ape, @edad, @gen, 1)"

            Using conexion As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@nom", TbxNombres.Text.Trim())
                    cmd.Parameters.AddWithValue("@ape", TbxApellidos.Text.Trim())
                    cmd.Parameters.AddWithValue("@edad", If(TbxEdad.Text = "", DBNull.Value, TbxEdad.Text))
                    cmd.Parameters.AddWithValue("@gen", If(gen = "", DBNull.Value, gen))

                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Estudiante registrado con éxito!", "Excelente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridEstudiantes()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        If idEstudianteSeleccionado = -1 Then Return

        Try
            Dim gen As String = If(RbtM.Checked, "M", If(RbtF.Checked, "F", ""))
            Dim sql As String = "UPDATE Estudiantes SET Nombres=@nom, Apellidos=@ape, Edad=@edad, Genero=@gen WHERE EstudianteID=@id"

            Using conexion As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@nom", TbxNombres.Text.Trim())
                    cmd.Parameters.AddWithValue("@ape", TbxApellidos.Text.Trim())
                    cmd.Parameters.AddWithValue("@edad", If(TbxEdad.Text = "", DBNull.Value, TbxEdad.Text))
                    cmd.Parameters.AddWithValue("@gen", If(gen = "", DBNull.Value, gen))
                    cmd.Parameters.AddWithValue("@id", idEstudianteSeleccionado)

                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Datos actualizados correctamente!", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridEstudiantes()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        If idEstudianteSeleccionado = -1 Then Return

        Dim resp As DialogResult = MessageBox.Show("¿Estás seguro de que deseas eliminar permanentemente a este estudiante?", "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If resp = DialogResult.Yes Then
            Try
                Using conexion As New SqlConnection(cadenaConexion)
                    Dim sql As String = "DELETE FROM Estudiantes WHERE EstudianteID = @id"
                    Using cmd As New SqlCommand(sql, conexion)
                        cmd.Parameters.AddWithValue("@id", idEstudianteSeleccionado)
                        conexion.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Estudiante eliminado del sistema.", "Borrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ActualizarGridEstudiantes()
                LimpiarCampos()
            Catch ex As Exception
                MessageBox.Show("No se puede eliminar porque este estudiante ya tiene notas vinculadas en el sistema. Primero debes borrar sus notas.", "Integridad Referencial", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' 4. LIMPIEZA Y NAVEGACIÓN
    ' =====================================================================
    Private Sub LimpiarCampos()
        TbxNombres.Clear()
        TbxApellidos.Clear()
        TbxEdad.Clear()
        RbtM.Checked = False
        RbtF.Checked = False

        ' Reseteamos la memoria y los botones
        idEstudianteSeleccionado = -1
        BtnAgregar.Enabled = True
        BtnActualizar.Enabled = False
        BtnEliminar.Enabled = False

        ' Quitamos la selección visual del Grid
        DgbRegistroEstudiantes.ClearSelection()
    End Sub



    Private Sub Estudiantes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ActualizarGridEstudiantes()
        LimpiarCampos()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim formNotas As New Nota()
        formNotas.Show()
        Me.Hide()
    End Sub

End Class