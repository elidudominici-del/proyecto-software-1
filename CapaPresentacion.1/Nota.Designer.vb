<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Nota
    Inherits System.Windows.Forms.Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Nota))
        TabPage3 = New TabPage()
        tbxNota2 = New Label()
        tbxNota3 = New Label()
        tbxNota = New Label()
        txtNota = New TextBox()
        TxtNota2 = New TextBox()
        TxtNota3 = New TextBox()
        BtnEliminar = New Button()
        DgbRegistroNotas = New DataGridView()
        Label7 = New Label()
        Label6 = New Label()
        TbxApellidos = New TextBox()
        TbxNombres = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        BtnEditar = New Button()
        BtnActualizar = New Button()
        BtnAgregar = New Button()
        TabControl2 = New TabControl()
        TabPage4 = New TabPage()
        BtnGenerarReporte = New Button()
        DgvListado = New DataGridView()
        Label8 = New Label()
        PanelEstudiantes = New Panel()
        Pclogo = New PictureBox()
        PictureBox4 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        txtestudiante = New Button()
        Label1 = New Label()
        Panel2 = New Panel()
        Panel1 = New Panel()
        TabPage3.SuspendLayout()
        CType(DgbRegistroNotas, ComponentModel.ISupportInitialize).BeginInit()
        TabControl2.SuspendLayout()
        TabPage4.SuspendLayout()
        CType(DgvListado, ComponentModel.ISupportInitialize).BeginInit()
        PanelEstudiantes.SuspendLayout()
        CType(Pclogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = SystemColors.ActiveBorder
        TabPage3.BorderStyle = BorderStyle.FixedSingle
        TabPage3.Controls.Add(tbxNota2)
        TabPage3.Controls.Add(tbxNota3)
        TabPage3.Controls.Add(tbxNota)
        TabPage3.Controls.Add(txtNota)
        TabPage3.Controls.Add(TxtNota2)
        TabPage3.Controls.Add(TxtNota3)
        TabPage3.Controls.Add(BtnEliminar)
        TabPage3.Controls.Add(DgbRegistroNotas)
        TabPage3.Controls.Add(Label7)
        TabPage3.Controls.Add(Label6)
        TabPage3.Controls.Add(TbxApellidos)
        TabPage3.Controls.Add(TbxNombres)
        TabPage3.Controls.Add(Label3)
        TabPage3.Controls.Add(Label2)
        TabPage3.Controls.Add(BtnEditar)
        TabPage3.Controls.Add(BtnActualizar)
        TabPage3.Controls.Add(BtnAgregar)
        TabPage3.Location = New Point(4, 27)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(592, 419)
        TabPage3.TabIndex = 0
        TabPage3.Text = "RegistroNotas"
        ' 
        ' tbxNota2
        ' 
        tbxNota2.AutoSize = True
        tbxNota2.Location = New Point(419, 63)
        tbxNota2.Name = "tbxNota2"
        tbxNota2.Size = New Size(42, 15)
        tbxNota2.TabIndex = 21
        tbxNota2.Text = "Nota 2"
        ' 
        ' tbxNota3
        ' 
        tbxNota3.AutoSize = True
        tbxNota3.Location = New Point(419, 90)
        tbxNota3.Name = "tbxNota3"
        tbxNota3.Size = New Size(40, 15)
        tbxNota3.TabIndex = 20
        tbxNota3.Text = "nota 3"
        ' 
        ' tbxNota
        ' 
        tbxNota.AutoSize = True
        tbxNota.Location = New Point(421, 29)
        tbxNota.Name = "tbxNota"
        tbxNota.Size = New Size(33, 15)
        tbxNota.TabIndex = 19
        tbxNota.Text = "Nota"
        tbxNota.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtNota
        ' 
        txtNota.Location = New Point(478, 21)
        txtNota.Name = "txtNota"
        txtNota.Size = New Size(82, 23)
        txtNota.TabIndex = 18
        ' 
        ' TxtNota2
        ' 
        TxtNota2.Location = New Point(478, 55)
        TxtNota2.Name = "TxtNota2"
        TxtNota2.Size = New Size(82, 23)
        TxtNota2.TabIndex = 17
        ' 
        ' TxtNota3
        ' 
        TxtNota3.Location = New Point(478, 87)
        TxtNota3.Name = "TxtNota3"
        TxtNota3.Size = New Size(82, 23)
        TxtNota3.TabIndex = 16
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
        ' DgbRegistroNotas
        ' 
        DgbRegistroNotas.AllowUserToAddRows = False
        DgbRegistroNotas.AllowUserToOrderColumns = True
        DgbRegistroNotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgbRegistroNotas.BackgroundColor = SystemColors.Info
        DgbRegistroNotas.BorderStyle = BorderStyle.None
        DgbRegistroNotas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DgbRegistroNotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgbRegistroNotas.Location = New Point(-2, 146)
        DgbRegistroNotas.Name = "DgbRegistroNotas"
        DgbRegistroNotas.RowHeadersVisible = False
        DataGridViewCellStyle1.BackColor = Color.Cyan
        DgbRegistroNotas.RowsDefaultCellStyle = DataGridViewCellStyle1
        DgbRegistroNotas.ShowEditingIcon = False
        DgbRegistroNotas.Size = New Size(594, 273)
        DgbRegistroNotas.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(300, 207)
        Label7.Name = "Label7"
        Label7.Size = New Size(0, 15)
        Label7.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(132, 128)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 15)
        Label6.TabIndex = 12
        ' 
        ' TbxApellidos
        ' 
        TbxApellidos.Location = New Point(278, 87)
        TbxApellidos.Name = "TbxApellidos"
        TbxApellidos.Size = New Size(119, 23)
        TbxApellidos.TabIndex = 8
        ' 
        ' TbxNombres
        ' 
        TbxNombres.Location = New Point(278, 36)
        TbxNombres.Name = "TbxNombres"
        TbxNombres.Size = New Size(119, 23)
        TbxNombres.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(278, 69)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 15)
        Label3.TabIndex = 4
        Label3.Text = "Apellidos:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(278, 18)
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
        ' BtnAgregar
        ' 
        BtnAgregar.BackColor = SystemColors.ActiveBorder
        BtnAgregar.Location = New Point(1, 21)
        BtnAgregar.Name = "BtnAgregar"
        BtnAgregar.Size = New Size(87, 27)
        BtnAgregar.TabIndex = 0
        BtnAgregar.Text = "AGREGAR"
        BtnAgregar.UseVisualStyleBackColor = False
        ' 
        ' TabControl2
        ' 
        TabControl2.Appearance = TabAppearance.FlatButtons
        TabControl2.Controls.Add(TabPage3)
        TabControl2.Controls.Add(TabPage4)
        TabControl2.Dock = DockStyle.Fill
        TabControl2.Location = New Point(0, 0)
        TabControl2.Name = "TabControl2"
        TabControl2.SelectedIndex = 0
        TabControl2.Size = New Size(600, 450)
        TabControl2.TabIndex = 0
        ' 
        ' TabPage4
        ' 
        TabPage4.BorderStyle = BorderStyle.FixedSingle
        TabPage4.Controls.Add(BtnGenerarReporte)
        TabPage4.Controls.Add(DgvListado)
        TabPage4.Controls.Add(Label8)
        TabPage4.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        TabPage4.Location = New Point(4, 27)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(3)
        TabPage4.Size = New Size(592, 419)
        TabPage4.TabIndex = 1
        TabPage4.Text = "Listado"
        TabPage4.UseVisualStyleBackColor = True
        ' 
        ' BtnGenerarReporte
        ' 
        BtnGenerarReporte.Location = New Point(208, 37)
        BtnGenerarReporte.Name = "BtnGenerarReporte"
        BtnGenerarReporte.Size = New Size(141, 35)
        BtnGenerarReporte.TabIndex = 3
        BtnGenerarReporte.Text = "GenerarReporte"
        BtnGenerarReporte.UseVisualStyleBackColor = True
        ' 
        ' DgvListado
        ' 
        DgvListado.AllowUserToAddRows = False
        DgvListado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvListado.BorderStyle = BorderStyle.Fixed3D
        DgvListado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvListado.Location = New Point(26, 90)
        DgvListado.Name = "DgvListado"
        DgvListado.Size = New Size(546, 286)
        DgvListado.TabIndex = 2
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(184, 3)
        Label8.Name = "Label8"
        Label8.Size = New Size(125, 19)
        Label8.TabIndex = 1
        Label8.Text = "ListadoEstudiantes"
        ' 
        ' PanelEstudiantes
        ' 
        PanelEstudiantes.Controls.Add(TabControl2)
        PanelEstudiantes.Dock = DockStyle.Fill
        PanelEstudiantes.Location = New Point(200, 0)
        PanelEstudiantes.Name = "PanelEstudiantes"
        PanelEstudiantes.Size = New Size(600, 450)
        PanelEstudiantes.TabIndex = 6
        ' 
        ' Pclogo
        ' 
        Pclogo.Image = CType(resources.GetObject("Pclogo.Image"), Image)
        Pclogo.Location = New Point(12, 12)
        Pclogo.Name = "Pclogo"
        Pclogo.Size = New Size(161, 75)
        Pclogo.SizeMode = PictureBoxSizeMode.Zoom
        Pclogo.TabIndex = 1
        Pclogo.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(25, 248)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(33, 27)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 10
        PictureBox4.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(28, 204)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(25, 25)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 9
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(25, 161)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(31, 28)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 8
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(25, 118)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(28, 31)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' Button4
        ' 
        Button4.Dock = DockStyle.Top
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.ControlLightLight
        Button4.Location = New Point(0, 235)
        Button4.Name = "Button4"
        Button4.Size = New Size(200, 40)
        Button4.TabIndex = 6
        Button4.Text = "Usuarios"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Dock = DockStyle.Top
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = SystemColors.ControlLightLight
        Button3.Location = New Point(0, 195)
        Button3.Name = "Button3"
        Button3.Size = New Size(200, 40)
        Button3.TabIndex = 5
        Button3.Text = "Notas"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Dock = DockStyle.Top
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.ControlLightLight
        Button2.Location = New Point(0, 155)
        Button2.Name = "Button2"
        Button2.Size = New Size(200, 40)
        Button2.TabIndex = 4
        Button2.Text = "Secciones"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' txtestudiante
        ' 
        txtestudiante.Dock = DockStyle.Top
        txtestudiante.FlatAppearance.BorderSize = 0
        txtestudiante.FlatStyle = FlatStyle.Flat
        txtestudiante.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtestudiante.ForeColor = SystemColors.ButtonHighlight
        txtestudiante.Location = New Point(0, 115)
        txtestudiante.Name = "txtestudiante"
        txtestudiante.Size = New Size(200, 40)
        txtestudiante.TabIndex = 3
        txtestudiante.Text = "Estudiantes"
        txtestudiante.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.WhiteSmoke
        Label1.Dock = DockStyle.Top
        Label1.Location = New Point(0, 100)
        Label1.Name = "Label1"
        Label1.Size = New Size(282, 15)
        Label1.TabIndex = 2
        Label1.Text = "_______________________________________________________"
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Pclogo)
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(200, 100)
        Panel2.TabIndex = 0
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlDarkDark
        Panel1.Controls.Add(PictureBox4)
        Panel1.Controls.Add(PictureBox3)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(Button4)
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(txtestudiante)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(200, 450)
        Panel1.TabIndex = 5
        ' 
        ' Nota
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(PanelEstudiantes)
        Controls.Add(Panel1)
        Name = "Nota"
        Text = "Nota"
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        CType(DgbRegistroNotas, ComponentModel.ISupportInitialize).EndInit()
        TabControl2.ResumeLayout(False)
        TabPage4.ResumeLayout(False)
        TabPage4.PerformLayout()
        CType(DgvListado, ComponentModel.ISupportInitialize).EndInit()
        PanelEstudiantes.ResumeLayout(False)
        CType(Pclogo, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents DgbRegistroNotas As DataGridView
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TbxApellidos As TextBox
    Friend WithEvents TbxNombres As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnActualizar As Button
    Friend WithEvents BtnAgregar As Button
    Friend WithEvents TabControl2 As TabControl
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents Label8 As Label
    Friend WithEvents PanelEstudiantes As Panel
    Friend WithEvents Pclogo As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents txtestudiante As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents tbxNota2 As Label
    Friend WithEvents tbxNota3 As Label
    Friend WithEvents tbxNota As Label
    Friend WithEvents txtNota As TextBox
    Friend WithEvents TxtNota2 As TextBox
    Friend WithEvents TxtNota3 As TextBox
    Friend WithEvents DgvListado As DataGridView
    Friend WithEvents BtnGenerarReporte As Button
End Class
