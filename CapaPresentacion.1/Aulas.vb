Imports System.Data.SqlClient
Imports MaterialSkin
Imports MaterialSkin.Controls

Public Class Aulas
    Inherits MaterialForm

    Dim idAulaSeleccionada As Integer = -1
    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"

    ' =====================================================================
    ' LOAD DEL FORMULARIO
    ' =====================================================================
    Private Sub Aulas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim skinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
        skinManager.Theme = MaterialSkinManager.Themes.LIGHT
        skinManager.ColorScheme = New ColorScheme(
            Primary.Teal700, Primary.Teal900, Primary.Teal500,
            Accent.Cyan200, TextShade.WHITE
        )

        Me.Text = "Gestión de Aulas"
        Me.BackColor = Color.FromArgb(245, 248, 250)

        AplicarEstilos()
        ActualizarGrid()
        LimpiarCampos()
    End Sub

    ' =====================================================================
    ' ESTILOS VISUALES
    ' =====================================================================
    Private Sub AplicarEstilos()
        EstiloBotonPrimario(BtnAgregarAula, Color.FromArgb(0, 150, 136))
        EstiloBotonPrimario(BtnActualizarAula, Color.FromArgb(33, 150, 243))
        EstiloBotonPeligro(BtnEliminarAula)

        EstiloTextBox(TbxAula)
        EstiloTextBox(TbxNombre)
        EstiloTextBox(TbxUbicacion)

        ChkActivo.Font = New Font("Segoe UI", 10)
        ChkActivo.ForeColor = Color.FromArgb(55, 71, 79)

        ' ChkCapacidad es NumericUpDown en el diseñador
        ChkCapacidad.Font = New Font("Segoe UI", 10)
        ChkCapacidad.Minimum = 0
        ChkCapacidad.Maximum = 9999

        EstiloGrid(DgbAulas)
    End Sub

    Private Sub EstiloBotonPrimario(btn As Button, color As Color)
        If btn IsNot Nothing Then
            btn.BackColor = color
            btn.ForeColor = Color.White
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            btn.Cursor = Cursors.Hand
            btn.Height = 38
        End If
    End Sub

    Private Sub EstiloBotonPeligro(btn As Button)
        If btn IsNot Nothing Then
            btn.BackColor = Color.FromArgb(244, 67, 54)
            btn.ForeColor = Color.White
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            btn.Cursor = Cursors.Hand
            btn.Height = 38
        End If
    End Sub

    Private Sub EstiloTextBox(tbx As TextBox)
        If tbx IsNot Nothing Then
            tbx.BorderStyle = BorderStyle.FixedSingle
            tbx.Font = New Font("Segoe UI", 10)
            tbx.BackColor = Color.White
            tbx.ForeColor = Color.FromArgb(38, 50, 56)
            tbx.Height = 30
        End If
    End Sub

    Private Sub EstiloGrid(dgv As DataGridView)
        If dgv IsNot Nothing Then
            dgv.BackgroundColor = Color.White
            dgv.BorderStyle = BorderStyle.None
            dgv.RowHeadersVisible = False
            dgv.GridColor = Color.FromArgb(220, 220, 220)
            dgv.Font = New Font("Segoe UI", 9)
            dgv.RowTemplate.Height = 36
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(224, 247, 250)
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136)
            dgv.DefaultCellStyle.SelectionForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 121, 107)
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersHeight = 42
            dgv.EnableHeadersVisualStyles = False
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End If
    End Sub

    ' =====================================================================
    ' LEER - GRID
    ' =====================================================================
    Private Sub ActualizarGrid()
        Try
            Dim sql As String =
                "SELECT AulaID, Nombre, Capacidad, Ubicacion, " &
                "CASE WHEN Activo = 1 THEN 'Sí' ELSE 'No' END AS Activo " &
                "FROM Aulas ORDER BY Nombre"

            Using conexion As New SqlConnection(cadenaConexion)
                Dim adaptador As New SqlDataAdapter(sql, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)

                DgbAulas.AutoGenerateColumns = True
                DgbAulas.DataSource = tabla
                DgbAulas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                DgbAulas.ReadOnly = True
                DgbAulas.AllowUserToAddRows = False

                If DgbAulas.Columns.Contains("AulaID") Then DgbAulas.Columns("AulaID").Visible = False
                If DgbAulas.Columns.Contains("Nombre") Then DgbAulas.Columns("Nombre").HeaderText = "Nombre del Aula"
                If DgbAulas.Columns.Contains("Capacidad") Then DgbAulas.Columns("Capacidad").HeaderText = "Capacidad"
                If DgbAulas.Columns.Contains("Ubicacion") Then DgbAulas.Columns("Ubicacion").HeaderText = "Ubicación"
                If DgbAulas.Columns.Contains("Activo") Then DgbAulas.Columns("Activo").HeaderText = "Activa"
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar aulas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' AGREGAR
    ' =====================================================================
    Private Sub BtnAgregarAula_Click(sender As Object, e As EventArgs) Handles BtnAgregarAula.Click
        If TbxNombre.Text.Trim() = "" Then
            MessageBox.Show("El nombre del aula es obligatorio.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sql As String =
                "INSERT INTO Aulas (Nombre, Capacidad, Ubicacion, Activo) " &
                "VALUES (@nom, @cap, @ubi, @act)"

            Using conexion As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@nom", TbxNombre.Text.Trim())
                    cmd.Parameters.AddWithValue("@cap", CInt(ChkCapacidad.Value))
                    cmd.Parameters.AddWithValue("@ubi", If(TbxUbicacion.Text.Trim() = "",
                                                DBNull.Value, CObj(TbxUbicacion.Text.Trim())))
                    cmd.Parameters.AddWithValue("@act", If(ChkActivo.Checked, 1, 0))
                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Aula registrada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGrid()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' ACTUALIZAR
    ' =====================================================================
    Private Sub BtnActualizarAula_Click(sender As Object, e As EventArgs) Handles BtnActualizarAula.Click
        If idAulaSeleccionada = -1 Then
            MessageBox.Show("Selecciona un aula de la tabla primero.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sql As String =
                "UPDATE Aulas SET Nombre=@nom, Capacidad=@cap, Ubicacion=@ubi, Activo=@act " &
                "WHERE AulaID=@id"

            Using conexion As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@nom", TbxNombre.Text.Trim())
                    cmd.Parameters.AddWithValue("@cap", CInt(ChkCapacidad.Value))
                    cmd.Parameters.AddWithValue("@ubi", If(TbxUbicacion.Text.Trim() = "",
                                                DBNull.Value, CObj(TbxUbicacion.Text.Trim())))
                    cmd.Parameters.AddWithValue("@act", If(ChkActivo.Checked, 1, 0))
                    cmd.Parameters.AddWithValue("@id", idAulaSeleccionada)
                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Aula actualizada correctamente!", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGrid()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' ELIMINAR
    ' =====================================================================
    Private Sub BtnEliminarAula_Click(sender As Object, e As EventArgs) Handles BtnEliminarAula.Click
        If idAulaSeleccionada = -1 Then
            MessageBox.Show("Selecciona un aula de la tabla primero.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim resp As DialogResult = MessageBox.Show(
            "¿Estás seguro de que deseas eliminar el aula """ & TbxNombre.Text & """?",
            "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If resp = DialogResult.Yes Then
            Try
                Using conexion As New SqlConnection(cadenaConexion)
                    Dim sql As String = "DELETE FROM Aulas WHERE AulaID = @id"
                    Using cmd As New SqlCommand(sql, conexion)
                        cmd.Parameters.AddWithValue("@id", idAulaSeleccionada)
                        conexion.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Aula eliminada del sistema.", "Borrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ActualizarGrid()
                LimpiarCampos()
            Catch ex As Exception
                MessageBox.Show("No se puede eliminar porque el aula tiene secciones vinculadas.",
                                "Integridad Referencial", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' SELECCIÓN EN EL GRID
    ' =====================================================================
    Private Sub DgbAulas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgbAulas.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgbAulas.Rows(e.RowIndex)
            Try
                idAulaSeleccionada = Convert.ToInt32(fila.Cells("AulaID").Value)
                TbxAula.Text = idAulaSeleccionada.ToString()
                TbxNombre.Text = fila.Cells("Nombre").Value.ToString()
                TbxUbicacion.Text = If(IsDBNull(fila.Cells("Ubicacion").Value), "",
                                       fila.Cells("Ubicacion").Value.ToString())

                ' ✅ ChkCapacidad es NumericUpDown — usamos .Value
                If Not IsDBNull(fila.Cells("Capacidad").Value) Then
                    ChkCapacidad.Value = Convert.ToDecimal(fila.Cells("Capacidad").Value)
                Else
                    ChkCapacidad.Value = 0
                End If

                ChkActivo.Checked = (fila.Cells("Activo").Value.ToString() = "Sí")

                BtnAgregarAula.Enabled = False
                BtnActualizarAula.Enabled = True
                BtnEliminarAula.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Error al seleccionar: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' LIMPIAR CAMPOS
    ' =====================================================================
    Private Sub LimpiarCampos()
        TbxAula.Clear()
        TbxNombre.Clear()
        TbxUbicacion.Clear()
        ChkCapacidad.Value = 0
        ChkActivo.Checked = True
        idAulaSeleccionada = -1
        TbxAula.ReadOnly = True
        TbxAula.BackColor = Color.FromArgb(236, 239, 241)
        BtnAgregarAula.Enabled = True
        BtnActualizarAula.Enabled = False
        BtnEliminarAula.Enabled = False
        DgbAulas.ClearSelection()
    End Sub

End Class