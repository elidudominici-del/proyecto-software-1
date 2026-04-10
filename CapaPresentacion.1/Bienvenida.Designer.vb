<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Bienvenida
    Inherits Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Bienvenida))
        Panel1 = New Panel()
        PictureBox7 = New PictureBox()
        BtnMaterias = New Button()
        PictureBox6 = New PictureBox()
        BtnAulas = New Button()
        PictureBox5 = New PictureBox()
        BtnMaestro = New Button()
        PictureBox4 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        BtnUsuarios = New Button()
        BtnNotas = New Button()
        BtnSecciones = New Button()
        btnestudiante = New Button()
        Label1 = New Label()
        Panel2 = New Panel()
        Pclogo = New PictureBox()
        Label2 = New Label()
        Panel3 = New Panel()
        Panel1.SuspendLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(Pclogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlDarkDark
        Panel1.Controls.Add(PictureBox7)
        Panel1.Controls.Add(BtnMaterias)
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(BtnAulas)
        Panel1.Controls.Add(PictureBox5)
        Panel1.Controls.Add(BtnMaestro)
        Panel1.Controls.Add(PictureBox4)
        Panel1.Controls.Add(PictureBox3)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(BtnUsuarios)
        Panel1.Controls.Add(BtnNotas)
        Panel1.Controls.Add(BtnSecciones)
        Panel1.Controls.Add(btnestudiante)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(218, 749)
        Panel1.TabIndex = 0
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(23, 354)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(33, 27)
        PictureBox7.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox7.TabIndex = 16
        PictureBox7.TabStop = False
        ' 
        ' BtnMaterias
        ' 
        BtnMaterias.FlatAppearance.BorderSize = 0
        BtnMaterias.FlatStyle = FlatStyle.Flat
        BtnMaterias.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnMaterias.ForeColor = SystemColors.ButtonHighlight
        BtnMaterias.Location = New Point(51, 354)
        BtnMaterias.Name = "BtnMaterias"
        BtnMaterias.Size = New Size(102, 26)
        BtnMaterias.TabIndex = 15
        BtnMaterias.Text = "Materias "
        BtnMaterias.UseVisualStyleBackColor = True
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(23, 321)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(33, 27)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 14
        PictureBox6.TabStop = False
        ' 
        ' BtnAulas
        ' 
        BtnAulas.FlatAppearance.BorderSize = 0
        BtnAulas.FlatStyle = FlatStyle.Flat
        BtnAulas.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnAulas.ForeColor = SystemColors.ButtonHighlight
        BtnAulas.Location = New Point(51, 321)
        BtnAulas.Name = "BtnAulas"
        BtnAulas.Size = New Size(102, 26)
        BtnAulas.TabIndex = 13
        BtnAulas.Text = "Aulas"
        BtnAulas.UseVisualStyleBackColor = True
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(23, 288)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(33, 27)
        PictureBox5.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox5.TabIndex = 12
        PictureBox5.TabStop = False
        ' 
        ' BtnMaestro
        ' 
        BtnMaestro.FlatAppearance.BorderSize = 0
        BtnMaestro.FlatStyle = FlatStyle.Flat
        BtnMaestro.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnMaestro.ForeColor = SystemColors.ControlLightLight
        BtnMaestro.Location = New Point(71, 281)
        BtnMaestro.Name = "BtnMaestro"
        BtnMaestro.Size = New Size(72, 40)
        BtnMaestro.TabIndex = 11
        BtnMaestro.Text = "Maestros"
        BtnMaestro.UseVisualStyleBackColor = True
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
        ' BtnUsuarios
        ' 
        BtnUsuarios.Dock = DockStyle.Top
        BtnUsuarios.FlatAppearance.BorderSize = 0
        BtnUsuarios.FlatStyle = FlatStyle.Flat
        BtnUsuarios.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnUsuarios.ForeColor = SystemColors.ControlLightLight
        BtnUsuarios.Location = New Point(0, 235)
        BtnUsuarios.Name = "BtnUsuarios"
        BtnUsuarios.Size = New Size(218, 40)
        BtnUsuarios.TabIndex = 6
        BtnUsuarios.Text = "Usuarios"
        BtnUsuarios.UseVisualStyleBackColor = True
        ' 
        ' BtnNotas
        ' 
        BtnNotas.Dock = DockStyle.Top
        BtnNotas.FlatAppearance.BorderSize = 0
        BtnNotas.FlatStyle = FlatStyle.Flat
        BtnNotas.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnNotas.ForeColor = SystemColors.ControlLightLight
        BtnNotas.Location = New Point(0, 195)
        BtnNotas.Name = "BtnNotas"
        BtnNotas.Size = New Size(218, 40)
        BtnNotas.TabIndex = 5
        BtnNotas.Text = "Notas"
        BtnNotas.UseVisualStyleBackColor = True
        ' 
        ' BtnSecciones
        ' 
        BtnSecciones.Dock = DockStyle.Top
        BtnSecciones.FlatAppearance.BorderSize = 0
        BtnSecciones.FlatStyle = FlatStyle.Flat
        BtnSecciones.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        BtnSecciones.ForeColor = SystemColors.ControlLightLight
        BtnSecciones.Location = New Point(0, 155)
        BtnSecciones.Name = "BtnSecciones"
        BtnSecciones.Size = New Size(218, 40)
        BtnSecciones.TabIndex = 4
        BtnSecciones.Text = "Secciones"
        BtnSecciones.UseVisualStyleBackColor = True
        ' 
        ' btnestudiante
        ' 
        btnestudiante.Dock = DockStyle.Top
        btnestudiante.FlatAppearance.BorderSize = 0
        btnestudiante.FlatStyle = FlatStyle.Flat
        btnestudiante.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnestudiante.ForeColor = SystemColors.ButtonHighlight
        btnestudiante.Location = New Point(0, 115)
        btnestudiante.Name = "btnestudiante"
        btnestudiante.Size = New Size(218, 40)
        btnestudiante.TabIndex = 3
        btnestudiante.Text = "Estudiantes"
        btnestudiante.UseVisualStyleBackColor = True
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
        Panel2.Size = New Size(218, 100)
        Panel2.TabIndex = 0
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
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 36.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.DimGray
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.Location = New Point(308, 100)
        Label2.Name = "Label2"
        Label2.Size = New Size(333, 65)
        Label2.TabIndex = 1
        Label2.Text = "Bienvenidos/A"
        ' 
        ' Panel3
        ' 
        Panel3.Dock = DockStyle.Fill
        Panel3.Location = New Point(218, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1094, 749)
        Panel3.TabIndex = 2
        ' 
        ' Bienvenida
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1312, 749)
        Controls.Add(Panel3)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "Bienvenida"
        Text = "Bienvenida"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        CType(Pclogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Pclogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnestudiante As Button
    Friend WithEvents BtnSecciones As Button
    Friend WithEvents BtnNotas As Button
    Friend WithEvents BtnUsuarios As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents BtnMaestro As Button
    Friend WithEvents Panel3 As Panel

    Friend WithEvents BtnAulas As Button
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents BtnMaterias As Button
End Class
