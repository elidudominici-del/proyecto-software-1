Imports System.Data.SqlClient

Public Class maestros

    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idSeleccionado As Integer = -1

    ' ================= LOAD =================
    Private Sub maestros_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()

        ' Opcional: llenar combo especialidad
        ComboBox1.Items.AddRange(New String() {"Matemáticas", "Programación", "Redes", "Inglés"})

        ' Opcional: llenar combo ingreso (años)
        For i As Integer = 2000 To Date.Now.Year
            ComboBox2.Items.Add(i.ToString())
        Next
    End Sub

    ' ================= CARGAR GRID =================
    Private Sub CargarDatos()
        Try
            Using conexion As New SqlConnection(cadenaConexion)
                Dim query As String = "SELECT * FROM Maestros"
                Dim adaptador As New SqlDataAdapter(query, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)
                DataGridView1.DataSource = tabla
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar datos: " & ex.Message)
        End Try
    End Sub

    ' ================= INSERT =================
    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            Using conexion As New SqlConnection(cadenaConexion)
                conexion.Open()

                Dim query As String = "INSERT INTO Maestros 
                (Nombres, Apellidos, Cedula, Telefono, Especialidad, Email, FechaIngreso, Departamento, Activo)
                VALUES (@nom, @ape, @ced, @tel, @esp, @email, @fecha, @dep, @activo)"

                Using cmd As New SqlCommand(query, conexion)
                    cmd.Parameters.AddWithValue("@nom", TextBox1.Text)
                    cmd.Parameters.AddWithValue("@ape", TextBox4.Text)
                    cmd.Parameters.AddWithValue("@ced", TextBox3.Text)
                    cmd.Parameters.AddWithValue("@tel", TextBox2.Text)
                    cmd.Parameters.AddWithValue("@esp", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("@email", TextBox5.Text)
                    cmd.Parameters.AddWithValue("@fecha", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("@dep", TextBox7.Text)
                    cmd.Parameters.AddWithValue("@activo", CheckBox1.Checked)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Registro guardado correctamente")
            LimpiarCampos()
            CargarDatos()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ================= SELECT GRID =================
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            idSeleccionado = Convert.ToInt32(fila.Cells("MaestroID").Value)

            TextBox3.Text = If(fila.Cells("Cedula").Value IsNot Nothing, fila.Cells("Cedula").Value.ToString(), "")
            TextBox1.Text = If(fila.Cells("Nombres").Value IsNot Nothing, fila.Cells("Nombres").Value.ToString(), "")
            TextBox4.Text = If(fila.Cells("Apellidos").Value IsNot Nothing, fila.Cells("Apellidos").Value.ToString(), "")
            ComboBox1.Text = If(fila.Cells("Especialidad").Value IsNot Nothing, fila.Cells("Especialidad").Value.ToString(), "")
            TextBox2.Text = If(fila.Cells("Telefono").Value IsNot Nothing, fila.Cells("Telefono").Value.ToString(), "")
            TextBox5.Text = If(fila.Cells("Email").Value IsNot Nothing, fila.Cells("Email").Value.ToString(), "")
            ComboBox2.Text = If(fila.Cells("FechaIngreso").Value IsNot Nothing, fila.Cells("FechaIngreso").Value.ToString(), "")
            TextBox7.Text = If(fila.Cells(8).Value IsNot Nothing, fila.Cells(8).Value.ToString(), "")

        End If
    End Sub

    ' ================= UPDATE =================
    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        If idSeleccionado = -1 Then
            MessageBox.Show("Selecciona un registro primero")
            Return
        End If

        Try
            Using conexion As New SqlConnection(cadenaConexion)
                conexion.Open()

                Dim query As String = "UPDATE Maestros SET
                Nombres=@nom,
                Apellidos=@ape,
                Cedula=@ced,
                Telefono=@tel,
                Especialidad=@esp,
                Email=@email,
                FechaIngreso=@fecha,
                Departamento=@dep,
                Activo=@activo
                WHERE MaestroID=@id"

                Using cmd As New SqlCommand(query, conexion)
                    cmd.Parameters.AddWithValue("@nom", TextBox1.Text)
                    cmd.Parameters.AddWithValue("@ape", TextBox4.Text)
                    cmd.Parameters.AddWithValue("@ced", TextBox3.Text)
                    cmd.Parameters.AddWithValue("@tel", TextBox2.Text)
                    cmd.Parameters.AddWithValue("@esp", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("@email", TextBox5.Text)
                    cmd.Parameters.AddWithValue("@fecha", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("@dep", TextBox7.Text)
                    cmd.Parameters.AddWithValue("@activo", CheckBox1.Checked)
                    cmd.Parameters.AddWithValue("@id", idSeleccionado)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Registro actualizado")
            LimpiarCampos()
            CargarDatos()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ================= DELETE =================
    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        If idSeleccionado = -1 Then
            MessageBox.Show("Selecciona un registro primero")
            Return
        End If

        Try
            Using conexion As New SqlConnection(cadenaConexion)
                conexion.Open()

                Dim query As String = "DELETE FROM Maestros WHERE MaestroID=@id"

                Using cmd As New SqlCommand(query, conexion)
                    cmd.Parameters.AddWithValue("@id", idSeleccionado)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Registro eliminado")
            LimpiarCampos()
            CargarDatos()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ================= LIMPIAR =================
    Private Sub LimpiarCampos()
        TextBox1.Clear()
        TextBox4.Clear()
        TextBox3.Clear()
        TextBox2.Clear()
        TextBox5.Clear()
        TextBox7.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        CheckBox1.Checked = False
        idSeleccionado = -1
    End Sub

    Private Sub BtnMaestro_Click(sender As Object, e As EventArgs)
        Dim frm As New maestros
        frm.Show
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Dim formSecciones As New secciones
        formSecciones.Show
    End Sub
End Class