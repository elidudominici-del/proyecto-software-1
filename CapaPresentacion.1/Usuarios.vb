Imports System.Data.SqlClient
Imports MaterialSkin
Imports MaterialSkin.Controls

Public Class Usuarios
    Inherits MaterialSkin.Controls.MaterialForm

    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idUsuarioSeleccionado As Integer = -1

    ' =====================================================================
    ' LOAD
    ' =====================================================================
    Private Sub Usuario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim skinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
        skinManager.Theme = MaterialSkinManager.Themes.LIGHT
        skinManager.ColorScheme = New ColorScheme(
            Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500,
            Accent.LightBlue200, TextShade.WHITE)

        Me.Text = "Gestión de Usuarios"
        Me.BackColor = Color.FromArgb(245, 245, 245)

        EstiloTextBox(TbxNombreUsuario)
        EstiloTextBox(TbxUsuarioId)
        EstiloTextBox(TbxRollId)
        EstiloTextBox(TbxEamail)
        EstiloTextBox(TbxContraseña)

        EstiloBotonPrimario(BtnAgregar5, Color.FromArgb(0, 150, 136))
        EstiloBotonPrimario(BtnActualizar4, Color.FromArgb(33, 150, 243))
        EstiloBotonPeligro(BtnEliminar4)

        EstiloGrid(DataGridView1)

        ' UsuarioId es solo lectura — se genera automático en SQL
        TbxUsuarioId.ReadOnly = True
        TbxUsuarioId.BackColor = Color.FromArgb(230, 230, 230)
        TbxUsuarioId.Text = "(auto)"

        ActualizarGridUsuarios()
        LimpiarCamposUsuario()
    End Sub

    ' =====================================================================
    ' GRID DE USUARIOS
    ' =====================================================================
    Private Sub ActualizarGridUsuarios()
        Try
            Dim sql As String =
                "SELECT u.UsuarioID, u.NombreUsuario, u.Contrasena, u.RolID, " &
                "       r.Nombre AS Rol, u.Email, u.Activo, u.FechaCreacion " &
                "FROM Usuarios u " &
                "LEFT JOIN Roles r ON u.RolID = r.RolID"

            Using con As New SqlConnection(cadenaConexion)
                Dim da As New SqlDataAdapter(sql, con)
                Dim dt As New DataTable()
                da.Fill(dt)

                DataGridView1.AutoGenerateColumns = True
                DataGridView1.DataSource = dt
                DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                DataGridView1.ReadOnly = True
                DataGridView1.AllowUserToAddRows = False

                ' Columnas ocultas
                If DataGridView1.Columns.Contains("UsuarioID") Then DataGridView1.Columns("UsuarioID").Visible = False
                If DataGridView1.Columns.Contains("RolID") Then DataGridView1.Columns("RolID").Visible = False

                ' Encabezados
                If DataGridView1.Columns.Contains("NombreUsuario") Then DataGridView1.Columns("NombreUsuario").HeaderText = "Usuario"
                If DataGridView1.Columns.Contains("Contrasena") Then DataGridView1.Columns("Contrasena").HeaderText = "Contraseña"
                If DataGridView1.Columns.Contains("Rol") Then DataGridView1.Columns("Rol").HeaderText = "Rol"
                If DataGridView1.Columns.Contains("Email") Then DataGridView1.Columns("Email").HeaderText = "Correo"
                If DataGridView1.Columns.Contains("Activo") Then DataGridView1.Columns("Activo").HeaderText = "Activo"
                If DataGridView1.Columns.Contains("FechaCreacion") Then DataGridView1.Columns("FechaCreacion").HeaderText = "Fecha Creación"

                ' ✅ Centrar datos en todas las columnas
                For Each col As DataGridViewColumn In DataGridView1.Columns
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                Next

                DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar usuarios: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        DataGridView1.Refresh()
        DataGridView1.Update()
    End Sub

    ' =====================================================================
    ' SELECCIONAR FILA → LLENAR CAMPOS
    ' =====================================================================
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
        Try
            idUsuarioSeleccionado = Convert.ToInt32(fila.Cells("UsuarioID").Value)
            TbxUsuarioId.Text = idUsuarioSeleccionado.ToString()
            TbxNombreUsuario.Text = fila.Cells("NombreUsuario").Value?.ToString()
            TbxContraseña.Text = fila.Cells("Contrasena").Value?.ToString()
            TbxEamail.Text = If(IsDBNull(fila.Cells("Email").Value), "", fila.Cells("Email").Value.ToString())

            ' ✅ RolID se llena correctamente aunque la columna esté oculta
            TbxRollId.Text = If(IsDBNull(fila.Cells("RolID").Value), "", fila.Cells("RolID").Value.ToString())

            ChbActivo.Checked = (fila.Cells("Activo").Value?.ToString() = "1" OrElse
                                 fila.Cells("Activo").Value?.ToString()?.ToLower() = "true")

            If Not IsDBNull(fila.Cells("FechaCreacion").Value) Then
                DtpDate.Value = Convert.ToDateTime(fila.Cells("FechaCreacion").Value)
            Else
                DtpDate.Value = DateTime.Now
            End If

            BtnAgregar5.Enabled = False
            BtnActualizar4.Enabled = True
            BtnEliminar4.Enabled = True
        Catch ex As Exception
            MessageBox.Show("Error al seleccionar: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' =====================================================================
    ' VALIDAR
    ' =====================================================================
    Private Function ValidarCamposUsuario() As Boolean
        If TbxNombreUsuario.Text.Trim() = "" OrElse
           TbxContraseña.Text.Trim() = "" OrElse
           TbxEamail.Text.Trim() = "" OrElse
           TbxRollId.Text.Trim() = "" Then
            MessageBox.Show("Nombre, Contraseña, Email y Rol ID son obligatorios.",
                            "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If Not IsNumeric(TbxRollId.Text.Trim()) Then
            MessageBox.Show("El Rol ID debe ser un número.", "Dato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    ' =====================================================================
    ' AGREGAR — ID se genera automático en SQL, campos se vacían al terminar
    ' =====================================================================
    Private Sub BtnAgregar5_Click(sender As Object, e As EventArgs) Handles BtnAgregar5.Click
        If Not ValidarCamposUsuario() Then Return
        Try
            Dim sql As String =
                "INSERT INTO Usuarios (NombreUsuario, Contrasena, RolID, Email, Activo, FechaCreacion) " &
                "VALUES (@nom, @pass, @rol, @email, @activo, @fecha)"
            Using con As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@nom", TbxNombreUsuario.Text.Trim())
                    cmd.Parameters.AddWithValue("@pass", TbxContraseña.Text.Trim())
                    cmd.Parameters.AddWithValue("@rol", Convert.ToInt32(TbxRollId.Text.Trim()))
                    cmd.Parameters.AddWithValue("@email", TbxEamail.Text.Trim())
                    cmd.Parameters.AddWithValue("@activo", If(ChbActivo.Checked, 1, 0))
                    cmd.Parameters.AddWithValue("@fecha", DtpDate.Value)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("¡Usuario registrado con éxito!", "Excelente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridUsuarios()
            LimpiarCamposUsuario() ' ✅ Vacía todos los campos después de agregar
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' ACTUALIZAR
    ' =====================================================================
    Private Sub BtnActualizar4_Click(sender As Object, e As EventArgs) Handles BtnActualizar4.Click
        If idUsuarioSeleccionado = -1 OrElse Not ValidarCamposUsuario() Then Return
        Try
            Dim sql As String =
                "UPDATE Usuarios SET NombreUsuario=@nom, Contrasena=@pass, RolID=@rol, " &
                "Email=@email, Activo=@activo, FechaCreacion=@fecha WHERE UsuarioID=@id"
            Using con As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@nom", TbxNombreUsuario.Text.Trim())
                    cmd.Parameters.AddWithValue("@pass", TbxContraseña.Text.Trim())
                    cmd.Parameters.AddWithValue("@rol", Convert.ToInt32(TbxRollId.Text.Trim()))
                    cmd.Parameters.AddWithValue("@email", TbxEamail.Text.Trim())
                    cmd.Parameters.AddWithValue("@activo", If(ChbActivo.Checked, 1, 0))
                    cmd.Parameters.AddWithValue("@fecha", DtpDate.Value)
                    cmd.Parameters.AddWithValue("@id", idUsuarioSeleccionado)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("¡Usuario actualizado correctamente!", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridUsuarios()
            LimpiarCamposUsuario()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' ELIMINAR
    ' =====================================================================
    Private Sub BtnEliminar4_Click(sender As Object, e As EventArgs) Handles BtnEliminar4.Click
        If idUsuarioSeleccionado = -1 Then Return
        If MessageBox.Show("¿Eliminar al usuario '" & TbxNombreUsuario.Text & "'?",
                           "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Using con As New SqlConnection(cadenaConexion)
                    Using cmd As New SqlCommand("DELETE FROM Usuarios WHERE UsuarioID=@id", con)
                        cmd.Parameters.AddWithValue("@id", idUsuarioSeleccionado)
                        con.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Usuario eliminado.", "Borrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ActualizarGridUsuarios()
                LimpiarCamposUsuario()
            Catch ex As Exception
                MessageBox.Show("No se puede eliminar: tiene registros vinculados.",
                                "Integridad Referencial", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' LIMPIAR — vacía todos los campos y pone UsuarioId en "(auto)"
    ' =====================================================================
    Private Sub LimpiarCamposUsuario()
        TbxUsuarioId.Text = "(auto)"   ' ✅ Muestra que se genera automático
        TbxNombreUsuario.Clear()
        TbxContraseña.Clear()
        TbxRollId.Clear()
        TbxEamail.Clear()
        ChbActivo.Checked = False
        DtpDate.Value = DateTime.Now
        idUsuarioSeleccionado = -1
        BtnAgregar5.Enabled = True
        BtnActualizar4.Enabled = False
        BtnEliminar4.Enabled = False
        DataGridView1.ClearSelection()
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