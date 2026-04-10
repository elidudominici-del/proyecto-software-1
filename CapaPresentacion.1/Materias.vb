Imports System.Data.SqlClient
Imports MaterialSkin
Imports MaterialSkin.Controls

Public Class Materias
    Inherits MaterialSkin.Controls.MaterialForm

    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idMateriaSeleccionada As Integer = -1

    ' =====================================================================
    ' LOAD
    ' =====================================================================
    Private Sub Materias_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim skinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
        skinManager.Theme = MaterialSkinManager.Themes.LIGHT
        skinManager.ColorScheme = New ColorScheme(
            Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500,
            Accent.LightBlue200, TextShade.WHITE)

        Me.Text = "Gestión de Materias"
        Me.BackColor = Color.FromArgb(245, 245, 245)

        EstiloTextBox(TbxMateriaId)
        EstiloTextBox(TbxNombre)
        EstiloTextBox(TbxCodigo)
        EstiloTextBox(TbxCreditos)
        EstiloTextBox(TbxDepartamentoId)

        EstiloBotonPrimario(BtnAgregar, Color.FromArgb(0, 150, 136))
        EstiloBotonPrimario(BtnActualizar, Color.FromArgb(33, 150, 243))
        EstiloBotonPeligro(BtnEliminar)

        EstiloGrid(DgvMaterias)

        TbxMateriaId.ReadOnly = True
        TbxMateriaId.BackColor = Color.FromArgb(230, 230, 230)
        TbxMateriaId.Text = "(auto)"

        ActualizarGrid()
        LimpiarCampos()
    End Sub

    ' =====================================================================
    ' GRID
    ' =====================================================================
    Private Sub ActualizarGrid()
        Try
            Dim sql As String = "SELECT MateriaID, Nombre, Codigo, Creditos, DepartamentoID FROM Materias ORDER BY MateriaID"
            Using con As New SqlConnection(cadenaConexion)
                Dim da As New SqlDataAdapter(sql, con)
                Dim dt As New DataTable()
                da.Fill(dt)

                DgvMaterias.AutoGenerateColumns = True
                DgvMaterias.DataSource = dt
                DgvMaterias.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                DgvMaterias.ReadOnly = True
                DgvMaterias.AllowUserToAddRows = False

                If DgvMaterias.Columns.Contains("MateriaID") Then DgvMaterias.Columns("MateriaID").Visible = False
                If DgvMaterias.Columns.Contains("Nombre") Then DgvMaterias.Columns("Nombre").HeaderText = "Nombre"
                If DgvMaterias.Columns.Contains("Codigo") Then DgvMaterias.Columns("Codigo").HeaderText = "Código"
                If DgvMaterias.Columns.Contains("Creditos") Then DgvMaterias.Columns("Creditos").HeaderText = "Créditos"
                If DgvMaterias.Columns.Contains("DepartamentoID") Then DgvMaterias.Columns("DepartamentoID").HeaderText = "Departamento ID"

                For Each col As DataGridViewColumn In DgvMaterias.Columns
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                Next

                DgvMaterias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar materias: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' SELECCIONAR FILA
    ' =====================================================================
    Private Sub DgvMaterias_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvMaterias.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = DgvMaterias.Rows(e.RowIndex)
        Try
            idMateriaSeleccionada = Convert.ToInt32(fila.Cells("MateriaID").Value)
            TbxMateriaId.Text = idMateriaSeleccionada.ToString()
            TbxNombre.Text = fila.Cells("Nombre").Value?.ToString()
            TbxCodigo.Text = fila.Cells("Codigo").Value?.ToString()
            TbxCreditos.Text = If(IsDBNull(fila.Cells("Creditos").Value), "", fila.Cells("Creditos").Value.ToString())
            TbxDepartamentoId.Text = If(IsDBNull(fila.Cells("DepartamentoID").Value), "", fila.Cells("DepartamentoID").Value.ToString())

            BtnAgregar.Enabled = False
            BtnActualizar.Enabled = True
            BtnEliminar.Enabled = True
        Catch ex As Exception
            MessageBox.Show("Error al seleccionar: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' =====================================================================
    ' VALIDAR
    ' =====================================================================
    Private Function ValidarCampos() As Boolean
        If TbxNombre.Text.Trim() = "" OrElse TbxCodigo.Text.Trim() = "" Then
            MessageBox.Show("Nombre y Código son obligatorios.",
                            "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If TbxCreditos.Text.Trim() <> "" AndAlso Not IsNumeric(TbxCreditos.Text.Trim()) Then
            MessageBox.Show("Créditos debe ser un número.", "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If TbxDepartamentoId.Text.Trim() <> "" AndAlso Not IsNumeric(TbxDepartamentoId.Text.Trim()) Then
            MessageBox.Show("Departamento ID debe ser un número.", "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    ' =====================================================================
    ' AGREGAR
    ' =====================================================================
    Private Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        If Not ValidarCampos() Then Return
        Try
            Dim sql As String =
                "INSERT INTO Materias (Nombre, Codigo, Creditos, DepartamentoID) " &
                "VALUES (@nom, @cod, @cred, @dep)"
            Using con As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@nom", TbxNombre.Text.Trim())
                    cmd.Parameters.AddWithValue("@cod", TbxCodigo.Text.Trim())
                    cmd.Parameters.AddWithValue("@cred", If(TbxCreditos.Text.Trim() = "", DBNull.Value, CObj(Convert.ToInt32(TbxCreditos.Text.Trim()))))
                    cmd.Parameters.AddWithValue("@dep", If(TbxDepartamentoId.Text.Trim() = "", DBNull.Value, CObj(Convert.ToInt32(TbxDepartamentoId.Text.Trim()))))
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("¡Materia registrada con éxito!", "Excelente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGrid()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' ACTUALIZAR
    ' =====================================================================
    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        If idMateriaSeleccionada = -1 OrElse Not ValidarCampos() Then Return
        Try
            Dim sql As String =
                "UPDATE Materias SET Nombre=@nom, Codigo=@cod, Creditos=@cred, DepartamentoID=@dep " &
                "WHERE MateriaID=@id"
            Using con As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@nom", TbxNombre.Text.Trim())
                    cmd.Parameters.AddWithValue("@cod", TbxCodigo.Text.Trim())
                    cmd.Parameters.AddWithValue("@cred", If(TbxCreditos.Text.Trim() = "", DBNull.Value, CObj(Convert.ToInt32(TbxCreditos.Text.Trim()))))
                    cmd.Parameters.AddWithValue("@dep", If(TbxDepartamentoId.Text.Trim() = "", DBNull.Value, CObj(Convert.ToInt32(TbxDepartamentoId.Text.Trim()))))
                    cmd.Parameters.AddWithValue("@id", idMateriaSeleccionada)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("¡Materia actualizada correctamente!", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGrid()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' ELIMINAR
    ' =====================================================================
    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        If idMateriaSeleccionada = -1 Then Return
        If MessageBox.Show("¿Eliminar la materia '" & TbxNombre.Text & "'?",
                           "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Using con As New SqlConnection(cadenaConexion)
                    Using cmd As New SqlCommand("DELETE FROM Materias WHERE MateriaID=@id", con)
                        cmd.Parameters.AddWithValue("@id", idMateriaSeleccionada)
                        con.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Materia eliminada.", "Borrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ActualizarGrid()
                LimpiarCampos()
            Catch ex As Exception
                MessageBox.Show("No se puede eliminar: tiene registros vinculados.",
                                "Integridad Referencial", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' LIMPIAR
    ' =====================================================================
    Private Sub LimpiarCampos()
        TbxMateriaId.Text = " "
        TbxNombre.Clear()
        TbxCodigo.Clear()
        TbxCreditos.Clear()
        TbxDepartamentoId.Clear()
        idMateriaSeleccionada = -1
        BtnAgregar.Enabled = True
        BtnActualizar.Enabled = False
        BtnEliminar.Enabled = False
        DgvMaterias.ClearSelection()
    End Sub

    ' =====================================================================
    ' ESTILOS
    ' =====================================================================
    Private Sub EstiloBotonPrimario(btn As Button, color As Color)
        If btn Is Nothing Then Return
        btn.BackColor = color
        btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        btn.Height = 36
    End Sub

    Private Sub EstiloBotonPeligro(btn As Button)
        If btn Is Nothing Then Return
        btn.BackColor = Color.FromArgb(244, 67, 54)
        btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        btn.Height = 36
    End Sub

    Private Sub EstiloTextBox(tbx As TextBox)
        If tbx Is Nothing Then Return
        tbx.BorderStyle = BorderStyle.FixedSingle
        tbx.Font = New Font("Segoe UI", 10)
        tbx.BackColor = Color.White
        tbx.ForeColor = Color.FromArgb(55, 71, 79)
        tbx.Height = 30
    End Sub

    Private Sub EstiloGrid(dgv As DataGridView)
        If dgv Is Nothing Then Return
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.RowHeadersVisible = False
        dgv.GridColor = Color.FromArgb(220, 220, 220)
        dgv.Font = New Font("Segoe UI", 9)
        dgv.RowTemplate.Height = 35
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136)
        dgv.DefaultCellStyle.SelectionForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 71, 79)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgv.ColumnHeadersHeight = 40
        dgv.EnableHeadersVisualStyles = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub


End Class