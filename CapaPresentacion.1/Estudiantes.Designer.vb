<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Estudiantes
    Inherits MaterialSkin.Controls.MaterialForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        DgbRegistroEstudiantes = New DataGridView()
        Label7 = New Label()
        Label6 = New Label()
        RbtF = New RadioButton()
        RbtM = New RadioButton()
        Label5 = New Label()
        TbxApellidos = New TextBox()
        TabControl2 = New TabControl()
        TabPage3 = New TabPage()
        BtnEliminar = New Button()
        TbxEdad = New TextBox()
        TbxNombres = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        BtnEditar = New Button()
        BtnActualizar = New Button()
        BtnAgregar3 = New Button()
        TabPage1 = New TabPage()
        TbxHoraDeEntrada = New TextBox()
        Label12 = New Label()
        TbxJustificacion = New TextBox()
        TbxObservacion = New TextBox()
        Label11 = New Label()
        Label1 = New Label()
        BtnActualizarAsistencia = New Button()
        BtnAgregarAsistencia = New Button()
        Label10 = New Label()
        DateTimePicker1 = New DateTimePicker()
        ComboBox2 = New ComboBox()
        Label9 = New Label()
        DgbAsistencia = New DataGridView()
        ComboBox1 = New ComboBox()
        Label8 = New Label()
        PanelEstudiantes = New Panel()
        BtnReporte2 = New Button()
        CType(DgbRegistroEstudiantes, ComponentModel.ISupportInitialize).BeginInit()
        TabControl2.SuspendLayout()
        TabPage3.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(DgbAsistencia, ComponentModel.ISupportInitialize).BeginInit()
        PanelEstudiantes.SuspendLayout()
        SuspendLayout()
        ' 
        ' DgbRegistroEstudiantes
        ' 
        DgbRegistroEstudiantes.AllowUserToAddRows = False
        DgbRegistroEstudiantes.AllowUserToOrderColumns = True
        DgbRegistroEstudiantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgbRegistroEstudiantes.BackgroundColor = SystemColors.Info
        DgbRegistroEstudiantes.BorderStyle = BorderStyle.None
        DgbRegistroEstudiantes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DgbRegistroEstudiantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgbRegistroEstudiantes.Location = New Point(-2, 160)
        DgbRegistroEstudiantes.Name = "DgbRegistroEstudiantes"
        DgbRegistroEstudiantes.RowHeadersVisible = False
        DataGridViewCellStyle1.BackColor = Color.Cyan
        DgbRegistroEstudiantes.RowsDefaultCellStyle = DataGridViewCellStyle1
        DgbRegistroEstudiantes.ShowEditingIcon = False
        DgbRegistroEstudiantes.Size = New Size(722, 312)
        DgbRegistroEstudiantes.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(297, 204)
        Label7.Name = "Label7"
        Label7.Size = New Size(0, 15)
        Label7.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(129, 125)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 15)
        Label6.TabIndex = 12
        ' 
        ' RbtF
        ' 
        RbtF.AutoSize = True
        RbtF.Location = New Point(224, 118)
        RbtF.Name = "RbtF"
        RbtF.Size = New Size(31, 19)
        RbtF.TabIndex = 11
        RbtF.TabStop = True
        RbtF.Text = "F"
        RbtF.UseVisualStyleBackColor = True
        ' 
        ' RbtM
        ' 
        RbtM.AutoSize = True
        RbtM.Location = New Point(182, 116)
        RbtM.Name = "RbtM"
        RbtM.Size = New Size(36, 19)
        RbtM.TabIndex = 10
        RbtM.TabStop = True
        RbtM.Text = "M"
        RbtM.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(129, 118)
        Label5.Name = "Label5"
        Label5.Size = New Size(34, 15)
        Label5.TabIndex = 9
        Label5.Text = "Sexo:"
        ' 
        ' TbxApellidos
        ' 
        TbxApellidos.Location = New Point(191, 55)
        TbxApellidos.Name = "TbxApellidos"
        TbxApellidos.Size = New Size(82, 23)
        TbxApellidos.TabIndex = 8
        ' 
        ' TabControl2
        ' 
        TabControl2.Appearance = TabAppearance.FlatButtons
        TabControl2.Controls.Add(TabPage3)
        TabControl2.Controls.Add(TabPage1)
        TabControl2.Dock = DockStyle.Fill
        TabControl2.Location = New Point(0, 0)
        TabControl2.Name = "TabControl2"
        TabControl2.SelectedIndex = 0
        TabControl2.Size = New Size(1162, 721)
        TabControl2.TabIndex = 0
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = SystemColors.ActiveBorder
        TabPage3.BorderStyle = BorderStyle.FixedSingle
        TabPage3.Controls.Add(BtnEliminar)
        TabPage3.Controls.Add(DgbRegistroEstudiantes)
        TabPage3.Controls.Add(Label7)
        TabPage3.Controls.Add(Label6)
        TabPage3.Controls.Add(RbtF)
        TabPage3.Controls.Add(RbtM)
        TabPage3.Controls.Add(Label5)
        TabPage3.Controls.Add(TbxApellidos)
        TabPage3.Controls.Add(TbxEdad)
        TabPage3.Controls.Add(TbxNombres)
        TabPage3.Controls.Add(Label4)
        TabPage3.Controls.Add(Label3)
        TabPage3.Controls.Add(Label2)
        TabPage3.Controls.Add(BtnEditar)
        TabPage3.Controls.Add(BtnActualizar)
        TabPage3.Controls.Add(BtnAgregar3)
        TabPage3.Location = New Point(4, 27)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(1154, 690)
        TabPage3.TabIndex = 0
        TabPage3.Text = "RegistroEstudiantes"
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.BackColor = SystemColors.AppWorkspace
        BtnEliminar.Location = New Point(3, 111)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(87, 29)
        BtnEliminar.TabIndex = 15
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = False
        ' 
        ' TbxEdad
        ' 
        TbxEdad.Location = New Point(191, 84)
        TbxEdad.Name = "TbxEdad"
        TbxEdad.Size = New Size(82, 23)
        TbxEdad.TabIndex = 7
        ' 
        ' TbxNombres
        ' 
        TbxNombres.Location = New Point(191, 26)
        TbxNombres.Name = "TbxNombres"
        TbxNombres.Size = New Size(82, 23)
        TbxNombres.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(129, 91)
        Label4.Name = "Label4"
        Label4.Size = New Size(36, 15)
        Label4.TabIndex = 5
        Label4.Text = "Edad:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(129, 61)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 15)
        Label3.TabIndex = 4
        Label3.Text = "Apellidos:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(129, 33)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 15)
        Label2.TabIndex = 3
        Label2.Text = "Nombres:"
        ' 
        ' BtnEditar
        ' 
        BtnEditar.BackColor = SystemColors.ActiveBorder
        BtnEditar.Location = New Point(3, 80)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.Size = New Size(86, 26)
        BtnEditar.TabIndex = 2
        BtnEditar.Text = "EDITAR"
        BtnEditar.UseVisualStyleBackColor = False
        ' 
        ' BtnActualizar
        ' 
        BtnActualizar.BackColor = SystemColors.ActiveBorder
        BtnActualizar.Location = New Point(3, 51)
        BtnActualizar.Name = "BtnActualizar"
        BtnActualizar.Size = New Size(86, 28)
        BtnActualizar.TabIndex = 1
        BtnActualizar.Text = "ACTUALIZAR"
        BtnActualizar.UseVisualStyleBackColor = False
        ' 
        ' BtnAgregar3
        ' 
        BtnAgregar3.BackColor = SystemColors.ActiveBorder
        BtnAgregar3.Location = New Point(1, 21)
        BtnAgregar3.Name = "BtnAgregar3"
        BtnAgregar3.Size = New Size(87, 27)
        BtnAgregar3.TabIndex = 0
        BtnAgregar3.Text = "AGREGAR"
        BtnAgregar3.UseVisualStyleBackColor = False
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(BtnReporte2)
        TabPage1.Controls.Add(TbxHoraDeEntrada)
        TabPage1.Controls.Add(Label12)
        TabPage1.Controls.Add(TbxJustificacion)
        TabPage1.Controls.Add(TbxObservacion)
        TabPage1.Controls.Add(Label11)
        TabPage1.Controls.Add(Label1)
        TabPage1.Controls.Add(BtnActualizarAsistencia)
        TabPage1.Controls.Add(BtnAgregarAsistencia)
        TabPage1.Controls.Add(Label10)
        TabPage1.Controls.Add(DateTimePicker1)
        TabPage1.Controls.Add(ComboBox2)
        TabPage1.Controls.Add(Label9)
        TabPage1.Controls.Add(DgbAsistencia)
        TabPage1.Controls.Add(ComboBox1)
        TabPage1.Controls.Add(Label8)
        TabPage1.Location = New Point(4, 27)
        TabPage1.Name = "TabPage1"
        TabPage1.Size = New Size(1154, 690)
        TabPage1.TabIndex = 1
        TabPage1.Text = "asistencia"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TbxHoraDeEntrada
        ' 
        TbxHoraDeEntrada.Location = New Point(299, 137)
        TbxHoraDeEntrada.Name = "TbxHoraDeEntrada"
        TbxHoraDeEntrada.Size = New Size(132, 23)
        TbxHoraDeEntrada.TabIndex = 22
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(193, 140)
        Label12.Name = "Label12"
        Label12.Size = New Size(90, 15)
        Label12.TabIndex = 21
        Label12.Text = "hora de entrada"
        ' 
        ' TbxJustificacion
        ' 
        TbxJustificacion.Location = New Point(299, 109)
        TbxJustificacion.Name = "TbxJustificacion"
        TbxJustificacion.Size = New Size(193, 23)
        TbxJustificacion.TabIndex = 20
        ' 
        ' TbxObservacion
        ' 
        TbxObservacion.Location = New Point(299, 80)
        TbxObservacion.Multiline = True
        TbxObservacion.Name = "TbxObservacion"
        TbxObservacion.Size = New Size(193, 23)
        TbxObservacion.TabIndex = 19
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(211, 114)
        Label11.Name = "Label11"
        Label11.Size = New Size(72, 15)
        Label11.TabIndex = 18
        Label11.Text = "Justificacion"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(210, 88)
        Label1.Name = "Label1"
        Label1.Size = New Size(73, 15)
        Label1.TabIndex = 17
        Label1.Text = "Observacion"
        ' 
        ' BtnActualizarAsistencia
        ' 
        BtnActualizarAsistencia.BackColor = SystemColors.ActiveBorder
        BtnActualizarAsistencia.Location = New Point(3, 88)
        BtnActualizarAsistencia.Name = "BtnActualizarAsistencia"
        BtnActualizarAsistencia.Size = New Size(103, 34)
        BtnActualizarAsistencia.TabIndex = 16
        BtnActualizarAsistencia.Text = "ACTUALIZAR"
        BtnActualizarAsistencia.UseVisualStyleBackColor = False
        ' 
        ' BtnAgregarAsistencia
        ' 
        BtnAgregarAsistencia.BackColor = SystemColors.ActiveBorder
        BtnAgregarAsistencia.Location = New Point(3, 56)
        BtnAgregarAsistencia.Name = "BtnAgregarAsistencia"
        BtnAgregarAsistencia.Size = New Size(102, 32)
        BtnAgregarAsistencia.TabIndex = 15
        BtnAgregarAsistencia.Text = "AGREGAR"
        BtnAgregarAsistencia.UseVisualStyleBackColor = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(217, 62)
        Label10.Name = "Label10"
        Label10.Size = New Size(39, 15)
        Label10.TabIndex = 14
        Label10.Text = "fecha:"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(262, 56)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(121, 23)
        DateTimePicker1.TabIndex = 13
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"Presente", "Ausente", "Excusa", "Tardanza"})
        ComboBox2.Location = New Point(262, 27)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(121, 23)
        ComboBox2.TabIndex = 12
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(211, 30)
        Label9.Name = "Label9"
        Label9.Size = New Size(45, 15)
        Label9.TabIndex = 11
        Label9.Text = "Estado:"
        ' 
        ' DgbAsistencia
        ' 
        DgbAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgbAsistencia.Location = New Point(-4, 168)
        DgbAsistencia.Name = "DgbAsistencia"
        DgbAsistencia.Size = New Size(561, 307)
        DgbAsistencia.TabIndex = 10
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(84, 27)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 23)
        ComboBox1.TabIndex = 9
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(8, 30)
        Label8.Name = "Label8"
        Label8.Size = New Size(70, 15)
        Label8.TabIndex = 7
        Label8.Text = "Estudiantes:"
        ' 
        ' PanelEstudiantes
        ' 
        PanelEstudiantes.Controls.Add(TabControl2)
        PanelEstudiantes.Dock = DockStyle.Fill
        PanelEstudiantes.Location = New Point(3, 64)
        PanelEstudiantes.Name = "PanelEstudiantes"
        PanelEstudiantes.Size = New Size(1162, 721)
        PanelEstudiantes.TabIndex = 4
        ' 
        ' BtnReporte2
        ' 
        BtnReporte2.BackColor = SystemColors.AppWorkspace
        BtnReporte2.Location = New Point(3, 119)
        BtnReporte2.Name = "BtnReporte2"
        BtnReporte2.Size = New Size(102, 36)
        BtnReporte2.TabIndex = 23
        BtnReporte2.Text = "Generar"
        BtnReporte2.UseVisualStyleBackColor = False
        ' 
        ' Estudiantes
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1168, 788)
        Controls.Add(PanelEstudiantes)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "Estudiantes"
        Text = "Notas"
        CType(DgbRegistroEstudiantes, ComponentModel.ISupportInitialize).EndInit()
        TabControl2.ResumeLayout(False)
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(DgbAsistencia, ComponentModel.ISupportInitialize).EndInit()
        PanelEstudiantes.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents DgbRegistroEstudiantes As DataGridView
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents RbtF As RadioButton
    Friend WithEvents RbtM As RadioButton
    Friend WithEvents Label5 As Label
    Friend WithEvents TbxApellidos As TextBox
    Friend WithEvents TabControl2 As TabControl
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TbxEdad As TextBox
    Friend WithEvents TbxNombres As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnActualizar As Button
    Friend WithEvents BtnAgregar3 As Button
    Friend WithEvents PanelEstudiantes As Panel
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents DgbAsistencia As DataGridView
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents BtnActualizarAsistencia As Button
    Friend WithEvents BtnAgregarAsistencia As Button
    Friend WithEvents Label11 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TbxJustificacion As TextBox
    Friend WithEvents TbxObservacion As TextBox
    Friend WithEvents TbxHoraDeEntrada As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents BtnReporte2 As Button
End Class
