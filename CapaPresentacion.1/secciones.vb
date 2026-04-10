Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class secciones

    Dim conexionString As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idDepartamento As Integer = -1
    Dim idSeccion As Integer = -1

    '================ LOAD =================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDepartamentos()
        CargarSecciones()
        DataGridView1.AllowUserToAddRows = False

        ' 2. Forzamos a que las columnas se estiren para cubrir el hueco gris
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' (Aquí seguramente tienes también el código que carga los datos de tu base de datos)
    End Sub


    '================ DEPARTAMENTOS =================

    Private Sub CargarDepartamentos()
        Using con As New SqlConnection(conexionString)
            Dim da As New SqlDataAdapter("SELECT * FROM Departamentos", con)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt
        End Using
    End Sub

    Private Sub btnGuardar1_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Using con As New SqlConnection(conexionString)
            con.Open()

            Dim cmd As New SqlCommand("INSERT INTO Departamentos (Nombre, Descripcion) VALUES (@n,@d)", con)
            cmd.Parameters.AddWithValue("@n", TextBox1.Text)
            cmd.Parameters.AddWithValue("@d", TextBox2.Text)

            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Departamento guardado")
        LimpiarDepartamentos()
        CargarDepartamentos()
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        If idDepartamento = -1 Then Exit Sub

        Using con As New SqlConnection(conexionString)
            con.Open()

            Dim cmd As New SqlCommand("UPDATE Departamentos SET Nombre=@n, Descripcion=@d WHERE DepartamentoID=@id", con)
            cmd.Parameters.AddWithValue("@n", TextBox1.Text)
            cmd.Parameters.AddWithValue("@d", TextBox2.Text)
            cmd.Parameters.AddWithValue("@id", idDepartamento)

            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Departamento actualizado")
        LimpiarDepartamentos()
        CargarDepartamentos()
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        If idDepartamento = -1 Then Exit Sub

        Using con As New SqlConnection(conexionString)
            con.Open()

            Dim cmd As New SqlCommand("DELETE FROM Departamentos WHERE DepartamentoID=@id", con)
            cmd.Parameters.AddWithValue("@id", idDepartamento)

            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Departamento eliminado")
        LimpiarDepartamentos()
        CargarDepartamentos()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 AndAlso Not DataGridView1.Rows(e.RowIndex).IsNewRow Then
            Dim fila = DataGridView1.Rows(e.RowIndex)

            ' Validamos que el ID no esté vacío antes de leerlo
            If Not IsDBNull(fila.Cells("DepartamentoID").Value) Then
                idDepartamento = fila.Cells("DepartamentoID").Value
                TextBox1.Text = fila.Cells("Nombre").Value.ToString()
                TextBox2.Text = fila.Cells("Descripcion").Value.ToString()
            End If
        End If
    End Sub

    Private Sub LimpiarDepartamentos()
        TextBox1.Clear()
        TextBox2.Clear()
        idDepartamento = -1
    End Sub


    '================ SECCIONES =================

    Private Sub CargarSecciones()
        Using con As New SqlConnection(conexionString)
            Dim da As New SqlDataAdapter("SELECT * FROM Secciones", con)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView2.DataSource = dt

            ' Quitamos la fila vacía y estiramos las columnas para este DataGridView también
            DataGridView2.AllowUserToAddRows = False
            DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End Using
    End Sub

    ' ATENCIÓN AQUÍ: Cambié "Handles BtnGuardar.Click" a "Handles BtnGuardar1.Click"
    ' Si tu botón de guardar de esta pestaña se llama distinto, cámbialo aquí.
    Private Sub Btnguardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar1.Click
        Try
            Using con As New SqlConnection(conexionString)
                con.Open()

                Dim cmd As New SqlCommand("
                INSERT INTO Secciones 
                (Nombre, MateriaID, MaestroID, AulaID, PeriodoID, Capacidad, Activo)
                VALUES (@n,@m,@ma,@a,@p,@c,1)", con)

                cmd.Parameters.AddWithValue("@n", TextBox6.Text)
                ' Convertimos a números enteros para que la base de datos no rechace los IDs
                cmd.Parameters.AddWithValue("@m", Convert.ToInt32(TextBox5.Text))
                cmd.Parameters.AddWithValue("@ma", Convert.ToInt32(TextBox4.Text))
                cmd.Parameters.AddWithValue("@a", Convert.ToInt32(TextBox3.Text))
                cmd.Parameters.AddWithValue("@p", Convert.ToInt32(TextBox8.Text))
                cmd.Parameters.AddWithValue("@c", Convert.ToInt32(TextBox7.Text))

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Sección guardada")
            LimpiarSecciones()
            CargarSecciones()
        Catch ex As Exception
            MessageBox.Show("Error al guardar. Asegúrate de poner NÚMEROS en Materia, Maestro, Aula, Periodo y Capacidad." & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnActualizar2_Click(sender As Object, e As EventArgs) Handles BtnActualizar1.Click
        If idSeccion = -1 Then
            MessageBox.Show("Selecciona una sección primero.")
            Exit Sub
        End If

        Try
            Using con As New SqlConnection(conexionString)
                con.Open()

                Dim cmd As New SqlCommand("
                UPDATE Secciones SET
                Nombre=@n,
                MateriaID=@m,
                MaestroID=@ma,
                AulaID=@a,
                PeriodoID=@p,
                Capacidad=@c
                WHERE SeccionID=@id", con)

                cmd.Parameters.AddWithValue("@n", TextBox6.Text)
                cmd.Parameters.AddWithValue("@m", Convert.ToInt32(TextBox5.Text))
                cmd.Parameters.AddWithValue("@ma", Convert.ToInt32(TextBox4.Text))
                cmd.Parameters.AddWithValue("@a", Convert.ToInt32(TextBox3.Text))
                cmd.Parameters.AddWithValue("@p", Convert.ToInt32(TextBox8.Text))
                cmd.Parameters.AddWithValue("@c", Convert.ToInt32(TextBox7.Text))
                cmd.Parameters.AddWithValue("@id", idSeccion)

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Sección actualizada")
            LimpiarSecciones()
            CargarSecciones()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnEliminar2_Click(sender As Object, e As EventArgs) Handles BtnEliminar1.Click
        If idSeccion = -1 Then
            MessageBox.Show("Selecciona una sección primero.")
            Exit Sub
        End If

        Using con As New SqlConnection(conexionString)
            con.Open()

            Dim cmd As New SqlCommand("DELETE FROM Secciones WHERE SeccionID=@id", con)
            cmd.Parameters.AddWithValue("@id", idSeccion)

            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Sección eliminada")
        LimpiarSecciones()
        CargarSecciones()
    End Sub

    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick
        ' Unificamos todo en un solo bloque seguro para que no explote
        If e.RowIndex >= 0 AndAlso Not DataGridView2.Rows(e.RowIndex).IsNewRow Then
            Dim fila = DataGridView2.Rows(e.RowIndex)

            If Not IsDBNull(fila.Cells("SeccionID").Value) Then
                idSeccion = Convert.ToInt32(fila.Cells("SeccionID").Value)

                TextBox6.Text = fila.Cells("Nombre").Value.ToString()
                TextBox5.Text = fila.Cells("MateriaID").Value.ToString()
                TextBox4.Text = fila.Cells("MaestroID").Value.ToString()
                TextBox3.Text = fila.Cells("AulaID").Value.ToString()
                TextBox8.Text = fila.Cells("PeriodoID").Value.ToString()
                TextBox7.Text = fila.Cells("Capacidad").Value.ToString()
            End If
        End If
    End Sub

    Private Sub LimpiarSecciones()
        TextBox6.Clear()
        TextBox5.Clear()
        TextBox4.Clear()
        TextBox3.Clear()
        TextBox8.Clear()
        TextBox7.Clear()
        idSeccion = -1
    End Sub

End Class