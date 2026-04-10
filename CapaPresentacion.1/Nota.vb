Imports System.Data.SqlClient
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports MaterialSkin

Public Class Nota

    ' Variable de conexión
    Dim cadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"
    Dim idEstudianteSeleccionado As Integer = -1 ' Variable vital para saber quién estamos editando

    ' =====================================================================
    ' 1. CARGA AUTOMÁTICA DEL GRID 
    ' =====================================================================
    Private Sub ActualizarGridNotas()

        Dim consultaSQL As String = "SELECT E.EstudianteID, E.Nombres, E.Apellidos, " &
            "MAX(CASE WHEN N.Tipo = 'Nota 1' THEN N.Valor END) AS Nota1, " &
            "MAX(CASE WHEN N.Tipo = 'Nota 2' THEN N.Valor END) AS Nota2, " &
            "MAX(CASE WHEN N.Tipo = 'Nota 3' THEN N.Valor END) AS Nota3, " &
            "MAX(CASE WHEN N.Tipo = 'Promedio Final' THEN N.Valor END) AS Promedio " &
            "FROM Estudiantes E " &
            "LEFT JOIN Notas N ON E.EstudianteID = N.InscripcionID " &
            "GROUP BY E.EstudianteID, E.Nombres, E.Apellidos"

        Try
            Using conexion As New SqlConnection(cadenaConexion)
                Dim adaptador As New SqlDataAdapter(consultaSQL, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)


                ' Activamos la autogeneración. El Grid se creará solo basándose en el SQL.
                DgbRegistroNotas.AutoGenerateColumns = True
                DgbRegistroNotas.DataSource = tabla
                DgvListado.DataSource = tabla
                ' Opcional: Ponemos títulos bonitos a las columnas automáticas
                If DgbRegistroNotas.Columns.Contains("EstudianteID") Then DgbRegistroNotas.Columns("EstudianteID").Visible = False
                If DgbRegistroNotas.Columns.Contains("Nota1") Then DgbRegistroNotas.Columns("Nota1").HeaderText = "Nota 1"
                If DgbRegistroNotas.Columns.Contains("Nota2") Then DgbRegistroNotas.Columns("Nota2").HeaderText = "Nota 2"
                If DgbRegistroNotas.Columns.Contains("Nota3") Then DgbRegistroNotas.Columns("Nota3").HeaderText = "Nota 3"

            End Using
        Catch ex As Exception
            MessageBox.Show("Error al sincronizar con la base de datos: " & ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' 2. SELECCIÓN DESDE EL GRID (Al tocar una fila) - AHORA SÍ FUNCIONA
    ' =====================================================================
    Private Sub DgbRegistroNotas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgbRegistroNotas.CellClick
        ' Validamos que no sea el clic en el encabezado
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgbRegistroNotas.Rows(e.RowIndex)

            Try
                ' Extraemos el ID (Columna automática que ocultamos)
                idEstudianteSeleccionado = Convert.ToInt32(fila.Cells("EstudianteID").Value)

                ' Rellenamos los TextBox (Usamos los nombres EXACTOS de la consulta SQL)
                TbxNombres.Text = fila.Cells("Nombres").Value.ToString()
                TbxApellidos.Text = fila.Cells("Apellidos").Value.ToString()

                ' Protección avanzada contra celdas vacías (DBNull)
                txtNota.Text = If(IsDBNull(fila.Cells("Nota1").Value), "", fila.Cells("Nota1").Value.ToString())
                TxtNota2.Text = If(IsDBNull(fila.Cells("Nota2").Value), "", fila.Cells("Nota2").Value.ToString())
                TxtNota3.Text = If(IsDBNull(fila.Cells("Nota3").Value), "", fila.Cells("Nota3").Value.ToString())


                ' Si la celda de promedio tiene algo (no es nula), significa que YA EXISTE en SQL
                If Not IsDBNull(fila.Cells("Promedio").Value) Then
                    BtnAgregar.Enabled = False ' PROHIBIDO duplicar (obligamos a actualizar)
                    BtnActualizar.Enabled = True
                    BtnEliminar.Enabled = True
                Else
                    BtnAgregar.Enabled = True ' Estudiante nuevo sin notas
                    BtnActualizar.Enabled = False
                    BtnEliminar.Enabled = False
                End If

            Catch ex As Exception
                MessageBox.Show("Error al mapear datos: " & ex.Message, "Error de Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End If
    End Sub

    ' =====================================================================
    ' 3. PROCESO DE GUARDADO / ACTUALIZACIÓN UNIFICADO
    ' =====================================================================
    Private Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        GuardarOActualizarNotas()
    End Sub

    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        GuardarOActualizarNotas()
    End Sub

    ' Lógica centralizada para evitar duplicar código
    Private Sub GuardarOActualizarNotas()
        If idEstudianteSeleccionado = -1 Then
            MessageBox.Show("Por favor, selecciona un estudiante de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Captura de datos y Cálculos
            Dim n1 As Decimal = If(IsNumeric(txtNota.Text), Convert.ToDecimal(txtNota.Text), 0)
            Dim n2 As Decimal = If(IsNumeric(TxtNota2.Text), Convert.ToDecimal(TxtNota2.Text), 0)
            Dim n3 As Decimal = If(IsNumeric(TxtNota3.Text), Convert.ToDecimal(TxtNota3.Text), 0)


            Dim promedio As Decimal = (n1 + n2 + n3) / 3

            Using conexion As New SqlConnection(cadenaConexion)
                conexion.Open()

                ' --- LA LLAVE DE SEGURIDAD CONTRA DUPLICADOS ---
                ' Primero borramos CUALQUIER nota previa de este alumno
                Dim sqlDelete As String = "DELETE FROM Notas WHERE InscripcionID = @id"
                Using cmdDel As New SqlCommand(sqlDelete, conexion)
                    cmdDel.Parameters.AddWithValue("@id", idEstudianteSeleccionado)
                    cmdDel.ExecuteNonQuery()
                End Using

                ' Insertamos los nuevos valores 
                Dim sqlInsert As String = "INSERT INTO Notas (InscripcionID, Tipo, Valor, FechaRegistro, RegistradoPor) VALUES (@id, @tipo, @val, GETDATE(), 'Sistema')"

                Dim InsertarUnaNota = Sub(tipoNota As String, valorNota As Decimal)
                                          Using cmdIns As New SqlCommand(sqlInsert, conexion)
                                              cmdIns.Parameters.AddWithValue("@id", idEstudianteSeleccionado)
                                              cmdIns.Parameters.AddWithValue("@tipo", tipoNota)
                                              cmdIns.Parameters.AddWithValue("@val", valorNota)
                                              cmdIns.ExecuteNonQuery()
                                          End Using
                                      End Sub

                InsertarUnaNota("Nota 1", n1)
                InsertarUnaNota("Nota 2", n2)
                InsertarUnaNota("Nota 3", n3)
                InsertarUnaNota("Promedio Final", promedio)
            End Using

            MessageBox.Show("¡Calificaciones procesadas con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ActualizarGridNotas() ' Refrescamos la tabla para ver los cambios
            LimpiarCajas()

        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error de Guardado", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =====================================================================
    ' 4. ELIMINACIÓN REAL EN BASE DE DATOS
    ' =====================================================================
    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        If idEstudianteSeleccionado = -1 Then Return

        Dim resp As DialogResult = MessageBox.Show("¿Borrar permanentemente todas las notas de este alumno en la base de datos?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If resp = DialogResult.Yes Then
            Using conexion As New SqlConnection(cadenaConexion)
                Dim sql As String = "DELETE FROM Notas WHERE InscripcionID = @id"
                Using cmd = New SqlCommand(sql, conexion)
                    cmd.Parameters.AddWithValue("@id", idEstudianteSeleccionado)
                    conexion.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            ActualizarGridNotas()
            LimpiarCajas()
        End If
    End Sub

    ' =====================================================================
    ' 5. NAVEGACIÓN Y LIMPIEZA
    ' =====================================================================
    Private Sub LimpiarCajas()
        TbxNombres.Clear() : TbxApellidos.Clear()
        txtNota.Clear() : TxtNota2.Clear() : TxtNota3.Clear()
        idEstudianteSeleccionado = -1
        BtnAgregar.Enabled = True

    End Sub

    Private Sub Nota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === MaterialSkin ===
        Dim skinManager = MaterialSkinManager.Instance
        skinManager.AddFormToManage(Me)
        skinManager.Theme = MaterialSkinManager.Themes.LIGHT
        skinManager.ColorScheme = New ColorScheme(
        Primary.BlueGrey800,
        Primary.BlueGrey900,
        Primary.BlueGrey500,
        Accent.LightBlue200,
        TextShade.WHITE
    )

        Me.Text = "Gestión de Notas"
        Me.BackColor = Color.FromArgb(245, 245, 245)

        ' === Botones ===
        EstiloBoton(BtnAgregar, Color.FromArgb(0, 150, 136))
        EstiloBoton(BtnActualizar, Color.FromArgb(33, 150, 243))
        EstiloBoton(BtnEditar, Color.FromArgb(255, 152, 0))
        EstiloBoton(BtnEliminar, Color.FromArgb(244, 67, 54))

        ' === TextBoxes ===
        EstiloTextBox(TbxNombres)
        EstiloTextBox(TbxApellidos)
        EstiloTextBox(txtNota)
        EstiloTextBox(TxtNota2)
        EstiloTextBox(TxtNota3)

        ' === Grid ===
        EstiloGrid(DgbRegistroNotas)

        ActualizarGridNotas()
    End Sub

    Private Sub EstiloBoton(btn As Button, color As Color)
        btn.BackColor = color
        btn.ForeColor = Color.White
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        btn.Height = 36
    End Sub

    Private Sub EstiloTextBox(tbx As TextBox)
        tbx.BorderStyle = BorderStyle.FixedSingle
        tbx.Font = New System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
        tbx.BackColor = Color.White
        tbx.ForeColor = Color.FromArgb(55, 71, 79)
    End Sub

    Private Sub EstiloGrid(dgv As DataGridView)
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.RowHeadersVisible = False
        dgv.GridColor = Color.FromArgb(220, 220, 220)
        dgv.Font = New System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold)
        dgv.RowTemplate.Height = 35
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.ForeColor = Color.FromArgb(55, 71, 79)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136)
        dgv.DefaultCellStyle.SelectionForeColor = Color.White
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 71, 79)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold)
        dgv.ColumnHeadersHeight = 40
        dgv.EnableHeadersVisualStyles = False
    End Sub

    Private Sub txtestudiante_Click(sender As Object, e As EventArgs)
        Estudiantes.Show
        Hide
    End Sub
    Private Sub txtUsuarios_Click(sender As Object, e As EventArgs)
        Usuarios.Show()
        Hide()
    End Sub

    Private Sub DgbRegistroNotas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgbRegistroNotas.CellContentClick

    End Sub

    Private Sub DgvListado_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvListado.CellContentClick

    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs)
        Dim frm As New Usuarios
        frm.Show
        Hide
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Dim frm As New maestros
        frm.Show
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Dim formSecciones As New secciones
        formSecciones.Show
    End Sub

    Private Sub BtnGenerarReporte2_Click(sender As Object, e As EventArgs) Handles BtnGenerarReporte2.Click

        ' 1. Validamos que la tabla tenga datos
        If DgbRegistroNotas.Rows.Count = 0 Then
            MessageBox.Show("No hay datos en la tabla para generar el reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Abrimos una ventana para que el usuario elija dónde guardar el PDF
        Dim dialogoGuardar As New SaveFileDialog()
        dialogoGuardar.Filter = "Archivo PDF|*.pdf"
        dialogoGuardar.Title = "Guardar Reporte"
        dialogoGuardar.FileName = "Reporte_" & DateTime.Now.ToString("ddMMyyyy") & ".pdf"

        If dialogoGuardar.ShowDialog() = DialogResult.OK Then
            Try
                ' 3. Configuramos el documento PDF (Tamaño A4 y márgenes)
                Dim doc As New Document(PageSize.A4, 30, 30, 30, 30)
                Dim archivo As New FileStream(dialogoGuardar.FileName, FileMode.Create)
                Dim escritor As PdfWriter = PdfWriter.GetInstance(doc, archivo)

                doc.Open()

                ' 4. DISEÑO: Agregamos el Título y la Fecha
                Dim fuenteTitulo As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
                Dim titulo As New Paragraph("REPORTE DEL SISTEMA ACADÉMICO", fuenteTitulo)
                titulo.Alignment = Element.ALIGN_CENTER
                doc.Add(titulo)

                Dim subtitulo As New Paragraph("Fecha de emisión: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                subtitulo.Alignment = Element.ALIGN_CENTER
                subtitulo.SpacingAfter = 20 ' Dejamos un espacio en blanco después del texto
                doc.Add(subtitulo)

                ' 5. Creamos la tabla PDF basándonos en las columnas del DataGridView
                Dim columnasVisibles As Integer = 0
                For Each col As DataGridViewColumn In DgbRegistroNotas.Columns
                    If col.Visible Then columnasVisibles += 1
                Next

                Dim tablaPdf As New PdfPTable(columnasVisibles)
                tablaPdf.WidthPercentage = 100 ' Que ocupe todo el ancho de la hoja

                ' 6. Rellenamos los ENCABEZADOS de la tabla
                Dim fuenteEncabezado As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)
                For Each columna As DataGridViewColumn In DgbRegistroNotas.Columns
                    If columna.Visible Then
                        Dim celda As New PdfPCell(New Phrase(columna.HeaderText, fuenteEncabezado))
                        celda.BackgroundColor = BaseColor.LIGHT_GRAY
                        celda.HorizontalAlignment = Element.ALIGN_CENTER
                        tablaPdf.AddCell(celda)
                    End If
                Next

                ' 7. Rellenamos los DATOS fila por fila
                Dim fuenteDatos As Font = FontFactory.GetFont(FontFactory.HELVETICA, 10)
                For Each fila As DataGridViewRow In DgbRegistroNotas.Rows
                    If Not fila.IsNewRow Then ' Ignoramos la fila vacía del final
                        For Each celda As DataGridViewCell In fila.Cells
                            If DgbRegistroNotas.Columns(celda.ColumnIndex).Visible Then
                                ' Verificamos que no sea nulo
                                Dim valor As String = If(celda.Value IsNot Nothing, celda.Value.ToString(), "")
                                tablaPdf.AddCell(New Phrase(valor, fuenteDatos))
                            End If
                        Next
                    End If
                Next

                ' 8. Pegamos la tabla en el documento y cerramos
                doc.Add(tablaPdf)
                doc.Close()
                archivo.Close()

                ' 9. Preguntamos si quiere abrir el PDF de una vez
                Dim respuesta As DialogResult = MessageBox.Show("¡Reporte generado con éxito! ¿Deseas abrirlo ahora?", "Éxito", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                If respuesta = DialogResult.Yes Then
                    Process.Start(dialogoGuardar.FileName)
                End If

            Catch ex As Exception
                MessageBox.Show("Error al generar el PDF: " & ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class