Imports System.Data.SqlClient
Imports MaterialSkin
Imports MaterialSkin.Controls
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports System.IO

Public Class Estudiantes
    Inherits MaterialForm

    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idEstudianteSeleccionado As Integer = -1
    Dim idAsistenciaSeleccionada As Integer = -1

    ' =====================================================================
    ' LOAD DEL FORMULARIO
    ' =====================================================================
    Private Sub Estudiantes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim skinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
        skinManager.Theme = MaterialSkinManager.Themes.LIGHT
        skinManager.ColorScheme = New ColorScheme(
            Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500,
            Accent.LightBlue200, TextShade.WHITE
        )

        Me.Text = "Gestión de Estudiantes y Asistencia"
        Me.BackColor = Color.FromArgb(245, 245, 245)

        EstiloTextBox(TbxNombres)
        EstiloTextBox(TbxApellidos)
        EstiloTextBox(TbxEdad)
        EstiloTextBox(TbxObservacion)
        EstiloTextBox(TbxJustificacion)
        EstiloTextBox(TbxHoraDeEntrada)

        RbtM.FlatStyle = FlatStyle.Flat
        RbtM.Font = New System.Drawing.Font("Segoe UI", 10)
        RbtM.ForeColor = Color.FromArgb(55, 71, 79)
        RbtF.FlatStyle = FlatStyle.Flat
        RbtF.Font = New System.Drawing.Font("Segoe UI", 10)
        RbtF.ForeColor = Color.FromArgb(55, 71, 79)

        EstiloBotonPrimario(BtnAgregar3, Color.FromArgb(0, 150, 136))
        EstiloBotonPrimario(BtnActualizar, Color.FromArgb(33, 150, 243))
        EstiloBotonPeligro(BtnEliminar)
        EstiloBotonPrimario(BtnAgregarAsistencia, Color.FromArgb(0, 150, 136))
        EstiloBotonPrimario(BtnActualizarAsistencia, Color.FromArgb(33, 150, 243))

        EstiloGrid(DgbRegistroEstudiantes)
        EstiloGrid(DgbAsistencia)

        ' Deshabilitar controles de asistencia hasta elegir estudiante
        ComboBox2.Enabled = False
        DateTimePicker1.Enabled = False
        TbxHoraDeEntrada.Enabled = False
        TbxObservacion.Enabled = False
        TbxJustificacion.Enabled = False
        BtnAgregarAsistencia.Enabled = False
        BtnActualizarAsistencia.Enabled = False

        ActualizarGridEstudiantes()
        CargarListaEstudiantes()
        ActualizarGridAsistencia()

        LimpiarCampos()
        LimpiarAsistencia()
    End Sub

    ' =====================================================================
    ' 1. GESTIÓN DE ESTUDIANTES
    ' =====================================================================
    Private Sub ActualizarGridEstudiantes()
        Try
            Dim sql As String = "SELECT EstudianteID, Nombres, Apellidos, Edad, Genero FROM Estudiantes"
            Using conexion As New SqlConnection(cadenaConexion)
                Dim adaptador As New SqlDataAdapter(sql, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)

                DgbRegistroEstudiantes.AutoGenerateColumns = True
                DgbRegistroEstudiantes.DataSource = tabla
                DgbRegistroEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                DgbRegistroEstudiantes.ReadOnly = True
                DgbRegistroEstudiantes.AllowUserToAddRows = False

                If DgbRegistroEstudiantes.Columns.Contains("EstudianteID") Then
                    DgbRegistroEstudiantes.Columns("EstudianteID").Visible = False
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error en la tabla estudiantes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgbRegistroEstudiantes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgbRegistroEstudiantes.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgbRegistroEstudiantes.Rows(e.RowIndex)
            Try
                idEstudianteSeleccionado = Convert.ToInt32(fila.Cells("EstudianteID").Value)
                TbxNombres.Text = fila.Cells("Nombres").Value.ToString()
                TbxApellidos.Text = fila.Cells("Apellidos").Value.ToString()
                TbxEdad.Text = If(IsDBNull(fila.Cells("Edad").Value), "", fila.Cells("Edad").Value.ToString())

                If Not IsDBNull(fila.Cells("Genero").Value) Then
                    Dim gen As String = fila.Cells("Genero").Value.ToString().ToUpper()
                    RbtM.Checked = (gen = "M")
                    RbtF.Checked = (gen = "F")
                Else
                    RbtM.Checked = False
                    RbtF.Checked = False
                End If

                BtnAgregar3.Enabled = False
                BtnActualizar.Enabled = True
                BtnEliminar.Enabled = True
            Catch ex As Exception
                MessageBox.Show("Error al seleccionar: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    Private Sub BtnAgregar3_Click(sender As Object, e As EventArgs) Handles BtnAgregar3.Click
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
            CargarListaEstudiantes()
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
            CargarListaEstudiantes()
            ActualizarGridAsistencia()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        If idEstudianteSeleccionado = -1 Then Return
        Dim resp As DialogResult = MessageBox.Show("¿Estás seguro de que deseas eliminar permanentemente a este estudiante?",
                                                    "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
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
                CargarListaEstudiantes()
                ActualizarGridAsistencia()
                LimpiarCampos()
            Catch ex As Exception
                MessageBox.Show("No se puede eliminar porque este estudiante ya tiene notas o asistencias vinculadas.",
                                "Integridad Referencial", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End Try
        End If
    End Sub

    Private Sub LimpiarCampos()
        TbxNombres.Clear()
        TbxApellidos.Clear()
        TbxEdad.Clear()
        RbtM.Checked = False
        RbtF.Checked = False
        idEstudianteSeleccionado = -1
        BtnAgregar3.Enabled = True
        BtnActualizar.Enabled = False
        BtnEliminar.Enabled = False
        DgbRegistroEstudiantes.ClearSelection()
    End Sub

    ' =====================================================================
    ' 2. GESTIÓN DE ASISTENCIA
    ' =====================================================================
    Private Sub CargarListaEstudiantes()
        Try
            Using conexion As New SqlConnection(cadenaConexion)
                Dim sql As String =
                    "SELECT i.InscripcionID, " &
                    "       e.Nombres + ' ' + e.Apellidos AS NombreCompleto " &
                    "FROM Inscripciones i " &
                    "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
                    "WHERE e.Activo = 1 " &
                    "ORDER BY e.Apellidos, e.Nombres"

                Dim adaptador As New SqlDataAdapter(sql, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)

                ComboBox1.DataSource = tabla
                ComboBox1.DisplayMember = "NombreCompleto"
                ComboBox1.ValueMember = "InscripcionID"
                ComboBox1.SelectedIndex = -1
            End Using

            ComboBox2.Items.Clear()
            ComboBox2.Items.AddRange(New String() {"Presente", "Ausente", "Tardanza", "Excusa"})
        Catch ex As Exception
            Try
                Using conexion As New SqlConnection(cadenaConexion)
                    Dim sqlDirecto As String =
                        "SELECT EstudianteID AS InscripcionID, " &
                        "       Nombres + ' ' + Apellidos AS NombreCompleto " &
                        "FROM Estudiantes WHERE Activo = 1 " &
                        "ORDER BY Apellidos, Nombres"

                    Dim adaptador As New SqlDataAdapter(sqlDirecto, conexion)
                    Dim tabla As New DataTable()
                    adaptador.Fill(tabla)

                    ComboBox1.DataSource = tabla
                    ComboBox1.DisplayMember = "NombreCompleto"
                    ComboBox1.ValueMember = "InscripcionID"
                    ComboBox1.SelectedIndex = -1
                End Using

                ComboBox2.Items.Clear()
                ComboBox2.Items.AddRange(New String() {"Presente", "Ausente", "Tardanza", "Excusa"})
            Catch ex2 As Exception
                MessageBox.Show("Error al cargar estudiantes: " & ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Try
    End Sub

    ' Al elegir alumno se habilitan todos los controles de asistencia
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = -1 OrElse ComboBox1.SelectedValue Is Nothing Then Return

        ComboBox2.Enabled = True
        DateTimePicker1.Enabled = True
        TbxHoraDeEntrada.Enabled = True
        TbxObservacion.Enabled = True
        TbxJustificacion.Enabled = True
        BtnAgregarAsistencia.Enabled = True
    End Sub

    Private Sub ActualizarGridAsistencia()
        Try
            Using conexion As New SqlConnection(cadenaConexion)
                Dim sql As String =
                    "SELECT " &
                    "    a.AsistenciaID, " &
                    "    a.InscripcionID, " &
                    "    e.Nombres + ' ' + e.Apellidos AS Estudiante, " &
                    "    a.Fecha, " &
                    "    a.Estado, " &
                    "    a.HoraEntrada, " &
                    "    a.Observacion, " &
                    "    a.Justificacion " &
                    "FROM Asistencia a " &
                    "INNER JOIN Inscripciones i ON a.InscripcionID = i.InscripcionID " &
                    "INNER JOIN Estudiantes e   ON i.EstudianteID  = e.EstudianteID " &
                    "ORDER BY a.Fecha DESC"

                Dim adaptador As New SqlDataAdapter(sql, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)

                DgbAsistencia.AutoGenerateColumns = True
                DgbAsistencia.DataSource = tabla
                DgbAsistencia.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                DgbAsistencia.ReadOnly = True
                DgbAsistencia.AllowUserToAddRows = False

                If DgbAsistencia.Columns.Contains("AsistenciaID") Then DgbAsistencia.Columns("AsistenciaID").Visible = False
                If DgbAsistencia.Columns.Contains("InscripcionID") Then DgbAsistencia.Columns("InscripcionID").Visible = False

                If DgbAsistencia.Columns.Contains("Estudiante") Then DgbAsistencia.Columns("Estudiante").HeaderText = "Estudiante"
                If DgbAsistencia.Columns.Contains("Fecha") Then DgbAsistencia.Columns("Fecha").HeaderText = "Fecha"
                If DgbAsistencia.Columns.Contains("Estado") Then DgbAsistencia.Columns("Estado").HeaderText = "Estado"
                If DgbAsistencia.Columns.Contains("HoraEntrada") Then DgbAsistencia.Columns("HoraEntrada").HeaderText = "Hora Entrada"
                If DgbAsistencia.Columns.Contains("Observacion") Then DgbAsistencia.Columns("Observacion").HeaderText = "Observación"
                If DgbAsistencia.Columns.Contains("Justificacion") Then DgbAsistencia.Columns("Justificacion").HeaderText = "Justificación"
            End Using
        Catch ex As Exception
            If idAsistenciaSeleccionada <> -1 Then
                MessageBox.Show("Error al cargar la asistencia: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    ' Formato automático HH:mm mientras el usuario escribe
    Private Sub TbxHoraDeEntrada_TextChanged(sender As Object, e As EventArgs) Handles TbxHoraDeEntrada.TextChanged
        Static procesando As Boolean = False
        If procesando Then Return
        procesando = True

        Dim solo As String = New String(TbxHoraDeEntrada.Text.Where(Function(c) Char.IsDigit(c)).ToArray())

        Select Case solo.Length
            Case 0
                TbxHoraDeEntrada.Text = ""
            Case 1, 2
                TbxHoraDeEntrada.Text = solo
            Case 3
                TbxHoraDeEntrada.Text = solo.Substring(0, 2) & ":" & solo.Substring(2, 1)
            Case Is >= 4
                solo = solo.Substring(0, 4)
                TbxHoraDeEntrada.Text = solo.Substring(0, 2) & ":" & solo.Substring(2, 2)
        End Select

        TbxHoraDeEntrada.SelectionStart = TbxHoraDeEntrada.Text.Length
        procesando = False
    End Sub

    ' Valida que la hora sea HH:mm antes de guardar
    Private Function ValidarHora(texto As String) As Object
        If texto.Trim() = "" Then Return DBNull.Value
        Dim resultado As TimeSpan
        If TimeSpan.TryParseExact(texto.Trim(), "hh\:mm", Nothing, resultado) Then
            Return resultado
        ElseIf TimeSpan.TryParseExact(texto.Trim(), "h\:mm", Nothing, resultado) Then
            Return resultado
        Else
            MessageBox.Show("La hora debe tener formato HH:mm (ej: 08:30).", "Hora inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TbxHoraDeEntrada.Focus()
            Return Nothing
        End If
    End Function

    Private Sub BtnAgregarAsis_Click(sender As Object, e As EventArgs) Handles BtnAgregarAsistencia.Click
        If ComboBox1.SelectedValue Is Nothing OrElse ComboBox2.Text = "" Then
            MessageBox.Show("Selecciona un estudiante y un estado.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim hora As Object = ValidarHora(TbxHoraDeEntrada.Text)
        If hora Is Nothing Then Return

        Try
            Dim sql As String =
                "INSERT INTO Asistencia (InscripcionID, Fecha, Estado, HoraEntrada, Observacion, Justificacion) " &
                "VALUES (@ins, @fec, @estd, @hora, @obs, @jus)"

            Using conexion As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@ins", ComboBox1.SelectedValue)
                    cmd.Parameters.AddWithValue("@fec", DateTimePicker1.Value.Date)
                    cmd.Parameters.AddWithValue("@estd", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("@hora", hora)
                    cmd.Parameters.AddWithValue("@obs", If(TbxObservacion.Text.Trim() = "", DBNull.Value, TbxObservacion.Text.Trim()))
                    cmd.Parameters.AddWithValue("@jus", If(TbxJustificacion.Text.Trim() = "", DBNull.Value, TbxJustificacion.Text.Trim()))
                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Asistencia registrada!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridAsistencia()
            LimpiarAsistencia()
        Catch ex As Exception
            MessageBox.Show("Error al guardar asistencia: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnActualizarAsis_Click(sender As Object, e As EventArgs) Handles BtnActualizarAsistencia.Click
        If idAsistenciaSeleccionada = -1 Then
            MessageBox.Show("Selecciona una fila de la tabla primero.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim hora As Object = ValidarHora(TbxHoraDeEntrada.Text)
        If hora Is Nothing Then Return

        Try
            Dim sql As String =
                "UPDATE Asistencia " &
                "SET InscripcionID=@ins, Fecha=@fec, Estado=@estd, HoraEntrada=@hora, Observacion=@obs, Justificacion=@jus " &
                "WHERE AsistenciaID=@id"

            Using conexion As New SqlConnection(cadenaConexion)
                Using cmd As New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@ins", ComboBox1.SelectedValue)
                    cmd.Parameters.AddWithValue("@fec", DateTimePicker1.Value.Date)
                    cmd.Parameters.AddWithValue("@estd", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("@hora", hora)
                    cmd.Parameters.AddWithValue("@obs", If(TbxObservacion.Text.Trim() = "", DBNull.Value, TbxObservacion.Text.Trim()))
                    cmd.Parameters.AddWithValue("@jus", If(TbxJustificacion.Text.Trim() = "", DBNull.Value, TbxJustificacion.Text.Trim()))
                    cmd.Parameters.AddWithValue("@id", idAsistenciaSeleccionada)
                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("¡Asistencia actualizada!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridAsistencia()
            LimpiarAsistencia()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar asistencia: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgbAsistencia_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgbAsistencia.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgbAsistencia.Rows(e.RowIndex)
            Try
                idAsistenciaSeleccionada = Convert.ToInt32(fila.Cells("AsistenciaID").Value)
                ComboBox1.SelectedValue = fila.Cells("InscripcionID").Value
                DateTimePicker1.Value = Convert.ToDateTime(fila.Cells("Fecha").Value)
                ComboBox2.Text = fila.Cells("Estado").Value.ToString()

                ' ── Hora de entrada: acepta TimeSpan, String o NULL ──
                If IsDBNull(fila.Cells("HoraEntrada").Value) OrElse fila.Cells("HoraEntrada").Value Is Nothing Then
                    TbxHoraDeEntrada.Text = ""
                Else
                    Dim valorHora As Object = fila.Cells("HoraEntrada").Value

                    If TypeOf valorHora Is TimeSpan Then
                        ' Viene como TimeSpan (lo normal en SQL time)
                        TbxHoraDeEntrada.Text = CType(valorHora, TimeSpan).ToString("hh\:mm")

                    ElseIf TypeOf valorHora Is String Then
                        ' Viene como texto — tomamos solo HH:mm
                        Dim txt As String = valorHora.ToString().Trim()
                        Dim ts As TimeSpan
                        If TimeSpan.TryParse(txt, ts) Then
                            TbxHoraDeEntrada.Text = ts.ToString("hh\:mm")
                        Else
                            TbxHoraDeEntrada.Text = If(txt.Length >= 5, txt.Substring(0, 5), txt)
                        End If

                    ElseIf TypeOf valorHora Is DateTime Then
                        ' Por si acaso llega como DateTime
                        TbxHoraDeEntrada.Text = CType(valorHora, DateTime).ToString("HH:mm")

                    Else
                        ' Intento genérico
                        Dim ts As TimeSpan
                        If TimeSpan.TryParse(valorHora.ToString(), ts) Then
                            TbxHoraDeEntrada.Text = ts.ToString("hh\:mm")
                        Else
                            TbxHoraDeEntrada.Text = ""
                        End If
                    End If
                End If

                TbxObservacion.Text = If(IsDBNull(fila.Cells("Observacion").Value), "", fila.Cells("Observacion").Value.ToString())
                TbxJustificacion.Text = If(IsDBNull(fila.Cells("Justificacion").Value), "", fila.Cells("Justificacion").Value.ToString())

                ComboBox2.Enabled = True
                DateTimePicker1.Enabled = True
                TbxHoraDeEntrada.Enabled = True
                TbxObservacion.Enabled = True
                TbxJustificacion.Enabled = True
                BtnAgregarAsistencia.Enabled = False
                BtnActualizarAsistencia.Enabled = True

            Catch ex As Exception
                MessageBox.Show("Error al seleccionar fila: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
        If DgbAsistencia.Columns.Contains("HoraEntrada") Then
            DgbAsistencia.Columns("HoraEntrada").DefaultCellStyle.Format = "hh\:mm"
        End If
    End Sub

    Private Sub LimpiarAsistencia()
        idAsistenciaSeleccionada = -1
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        DateTimePicker1.Value = DateTime.Now
        TbxHoraDeEntrada.Text = ""
        TbxObservacion.Text = ""
        TbxJustificacion.Text = ""

        ComboBox2.Enabled = False
        DateTimePicker1.Enabled = False
        TbxHoraDeEntrada.Enabled = False
        TbxObservacion.Enabled = False
        TbxJustificacion.Enabled = False
        BtnAgregarAsistencia.Enabled = False
        BtnActualizarAsistencia.Enabled = False
        DgbAsistencia.ClearSelection()
    End Sub

    ' =====================================================================
    ' 3. ESTILOS Y NAVEGACIÓN
    ' =====================================================================
    Private Sub EstiloBotonPrimario(btn As Button, color As Color)
        If btn IsNot Nothing Then
            btn.BackColor = color
            btn.ForeColor = Color.White
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            btn.Cursor = Cursors.Hand
            btn.Height = 36
        End If
    End Sub

    Private Sub EstiloBotonPeligro(btn As Button)
        If btn IsNot Nothing Then
            btn.BackColor = Color.FromArgb(244, 67, 54)
            btn.ForeColor = Color.White
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            btn.Cursor = Cursors.Hand
            btn.Height = 36
        End If
    End Sub

    Private Sub EstiloTextBox(tbx As TextBox)

        If tbx IsNot Nothing Then
            tbx.BorderStyle = BorderStyle.FixedSingle
            tbx.Font = New System.Drawing.Font("Segoe UI", 10)
            tbx.BackColor = Color.White
            tbx.ForeColor = Color.FromArgb(55, 71, 79)
            tbx.Height = 30
        End If
    End Sub

    Private Sub EstiloGrid(dgv As DataGridView)
        If dgv IsNot Nothing Then
            dgv.BackgroundColor = Color.White
            dgv.BorderStyle = BorderStyle.None
            dgv.RowHeadersVisible = False
            dgv.GridColor = Color.FromArgb(220, 220, 220)
            dgv.Font = New System.Drawing.Font("Segoe UI", 9)
            dgv.RowTemplate.Height = 35
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136)
            dgv.DefaultCellStyle.SelectionForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 71, 79)
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersHeight = 40
            dgv.EnableHeadersVisualStyles = False
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)
        Dim frm As New Usuarios
        frm.Show()
        Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)
        Dim formNotas As New Nota
        formNotas.Show()
        Hide()
    End Sub

    Private Sub BtnMaestro_Click(sender As Object, e As EventArgs)
        Dim frm As New maestros
        frm.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Dim formSecciones As New secciones
        formSecciones.Show()
    End Sub

    Private Sub TabPage3_Click(sender As Object, e As EventArgs) Handles TabPage3.Click

    End Sub


    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click
    End Sub

    Private Sub BtnReporte2_Click(sender As Object, e As EventArgs) Handles BtnReporte2.Click
        ' Validamos que el Grid tenga datos
        If DgbAsistencia.Rows.Count = 0 Then
            MessageBox.Show("No hay datos en la tabla de asistencia para generar un reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Configuración del diálogo para guardar el archivo
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "PDF Files (*.pdf)|*.pdf"
        sfd.FileName = "Reporte_Asistencia_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".pdf"

        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                ' Crear el documento iTextSharp (Tamaño Carta, Horizontal para que quepan todas las columnas)
                Dim doc As New Document(PageSize.LETTER.Rotate(), 10, 10, 20, 20)
                PdfWriter.GetInstance(doc, New FileStream(sfd.FileName, FileMode.Create))
                doc.Open()

                ' ─── ENCABEZADO DEL REPORTE ───
                Dim fuenteTitulo As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK)
                Dim fuenteSubtitulo As Font = FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.GRAY)

                Dim titulo As New Paragraph("REPORTE DETALLADO DE ASISTENCIA", fuenteTitulo)
                titulo.Alignment = Element.ALIGN_CENTER
                doc.Add(titulo)

                Dim subtitulo As New Paragraph("Generado el: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), fuenteSubtitulo)
                subtitulo.Alignment = Element.ALIGN_CENTER
                subtitulo.SpacingAfter = 20
                doc.Add(subtitulo)

                ' ─── CREACIÓN DE LA TABLA ───
                ' Definimos el número de columnas (omitimos las IDs ocultas)
                ' Columnas visibles en tu grid: Estudiante, Fecha, Estado, HoraEntrada, Observacion, Justificacion
                Dim pdftable As New PdfPTable(6)
                pdftable.WidthPercentage = 100
                ' Ajustamos los anchos proporcionales de las columnas
                Dim widths As Single() = New Single() {25.0F, 15.0F, 12.0F, 12.0F, 18.0F, 18.0F}
                pdftable.SetWidths(widths)

                ' Estilo para celdas de encabezado
                Dim fuenteHeader As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE)
                Dim colorHeader As New BaseColor(55, 71, 79) ' Color BlueGrey900 de tu tema

                ' Agregar Encabezados
                Dim nombresColumnas As String() = {"Estudiante", "Fecha", "Estado", "Hora", "Observación", "Justificación"}
                For Each colName As String In nombresColumnas
                    Dim cell As New PdfPCell(New Phrase(colName, fuenteHeader))
                    cell.BackgroundColor = colorHeader
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.Padding = 5
                    pdftable.AddCell(cell)
                Next

                ' ─── AGREGAR DATOS DEL GRID ───
                Dim fuenteCeldas As Font = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.BLACK)

                For Each row As DataGridViewRow In DgbAsistencia.Rows
                    If Not row.IsNewRow Then
                        ' Extraemos los datos basándonos en los nombres que definiste en ActualizarGridAsistencia
                        pdftable.AddCell(New Phrase(row.Cells("Estudiante").Value.ToString(), fuenteCeldas))

                        Dim fecha As Date = Convert.ToDateTime(row.Cells("Fecha").Value)
                        pdftable.AddCell(New Phrase(fecha.ToString("dd/MM/yyyy"), fuenteCeldas))

                        pdftable.AddCell(New Phrase(row.Cells("Estado").Value.ToString(), fuenteCeldas))

                        ' Validar Hora (TimeSpan)
                        Dim horaStr As String = ""
                        If Not IsDBNull(row.Cells("HoraEntrada").Value) Then
                            horaStr = row.Cells("HoraEntrada").Value.ToString()
                        End If
                        pdftable.AddCell(New Phrase(horaStr, fuenteCeldas))

                        pdftable.AddCell(New Phrase(If(IsDBNull(row.Cells("Observacion").Value), "", row.Cells("Observacion").Value.ToString()), fuenteCeldas))
                        pdftable.AddCell(New Phrase(If(IsDBNull(row.Cells("Justificacion").Value), "", row.Cells("Justificacion").Value.ToString()), fuenteCeldas))
                    End If
                Next

                doc.Add(pdftable)
                doc.Close()

                MessageBox.Show("Reporte PDF generado exitosamente.", "Reporte", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Opcional: Abrir el PDF automáticamente
                Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})

            Catch ex As Exception
                MessageBox.Show("Error al generar PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class