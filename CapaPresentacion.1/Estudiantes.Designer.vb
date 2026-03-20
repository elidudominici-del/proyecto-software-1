<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Estudiantes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Estudiantes))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Panel2 = New Panel()
        Pclogo = New PictureBox()
        Label1 = New Label()
        txtestudiante = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox4 = New PictureBox()
        Panel1 = New Panel()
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
        BtnAgregar = New Button()
        PanelEstudiantes = New Panel()
        Panel2.SuspendLayout()
        CType(Pclogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(DgbRegistroEstudiantes, ComponentModel.ISupportInitialize).BeginInit()
        TabControl2.SuspendLayout()
        TabPage3.SuspendLayout()
        PanelEstudiantes.SuspendLayout()
        SuspendLayout()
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
        ' Pclogo
        ' 
        Pclogo.BorderStyle = BorderStyle.FixedSingle
        Pclogo.Image = CType(resources.GetObject("Pclogo.Image"), Image)
        Pclogo.Location = New Point(-14, 0)
        Pclogo.Name = "Pclogo"
        Pclogo.Size = New Size(214, 100)
        Pclogo.SizeMode = PictureBoxSizeMode.Zoom
        Pclogo.TabIndex = 1
        Pclogo.TabStop = False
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
        ' PictureBox1
        ' 
        PictureBox1.BorderStyle = BorderStyle.FixedSingle
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(25, 118)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(28, 31)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.BorderStyle = BorderStyle.FixedSingle
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(25, 161)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(31, 28)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 8
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BorderStyle = BorderStyle.FixedSingle
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(28, 204)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(25, 25)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 9
        PictureBox3.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BorderStyle = BorderStyle.FixedSingle
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(25, 248)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(33, 27)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 10
        PictureBox4.TabStop = False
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
        Panel1.TabIndex = 2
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
        DgbRegistroEstudiantes.Size = New Size(631, 258)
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
        TabControl2.Dock = DockStyle.Fill
        TabControl2.Location = New Point(0, 0)
        TabControl2.Name = "TabControl2"
        TabControl2.SelectedIndex = 0
        TabControl2.Size = New Size(600, 450)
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
        TabPage3.Controls.Add(BtnAgregar)
        TabPage3.Location = New Point(4, 27)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(592, 419)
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
        ' PanelEstudiantes
        ' 
        PanelEstudiantes.Controls.Add(TabControl2)
        PanelEstudiantes.Dock = DockStyle.Fill
        PanelEstudiantes.Location = New Point(200, 0)
        PanelEstudiantes.Name = "PanelEstudiantes"
        PanelEstudiantes.Size = New Size(600, 450)
        PanelEstudiantes.TabIndex = 4
        ' 
        ' Estudiantes
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(PanelEstudiantes)
        Controls.Add(Panel1)
        Name = "Estudiantes"
        Text = "Notas"
        Panel2.ResumeLayout(False)
        CType(Pclogo, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DgbRegistroEstudiantes, ComponentModel.ISupportInitialize).EndInit()
        TabControl2.ResumeLayout(False)
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        PanelEstudiantes.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents Pclogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtestudiante As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Panel1 As Panel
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
    Friend WithEvents BtnAgregar As Button
    Friend WithEvents PanelEstudiantes As Panel
    Friend WithEvents BtnEliminar As Button
End Class
