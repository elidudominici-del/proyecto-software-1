<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Menu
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Menu))
        PanelMenu = New Panel()
        PictureBox4 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        txtestudiante = New Button()
        Label1 = New Label()
        PanelLogo = New Panel()
        Pclogo = New PictureBox()
        PanelApp = New Panel()
        PanelEstudiante = New Panel()
        Label2 = New Label()
        PanelMenu.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        PanelLogo.SuspendLayout()
        CType(Pclogo, ComponentModel.ISupportInitialize).BeginInit()
        PanelApp.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelMenu
        ' 
        PanelMenu.BackColor = Color.DimGray
        PanelMenu.Controls.Add(PictureBox4)
        PanelMenu.Controls.Add(PictureBox3)
        PanelMenu.Controls.Add(PictureBox2)
        PanelMenu.Controls.Add(PictureBox1)
        PanelMenu.Controls.Add(Button4)
        PanelMenu.Controls.Add(Button3)
        PanelMenu.Controls.Add(Button2)
        PanelMenu.Controls.Add(txtestudiante)
        PanelMenu.Controls.Add(Label1)
        PanelMenu.Controls.Add(PanelLogo)
        PanelMenu.Dock = DockStyle.Left
        PanelMenu.Location = New Point(0, 0)
        PanelMenu.Name = "PanelMenu"
        PanelMenu.Size = New Size(162, 432)
        PanelMenu.TabIndex = 0
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(12, 216)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(33, 27)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 8
        PictureBox4.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(18, 179)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(25, 25)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 7
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(12, 136)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(31, 28)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 6
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(12, 93)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(28, 31)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' Button4
        ' 
        Button4.Dock = DockStyle.Top
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.ControlLightLight
        Button4.Location = New Point(0, 210)
        Button4.Name = "Button4"
        Button4.Size = New Size(162, 40)
        Button4.TabIndex = 4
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
        Button3.Location = New Point(0, 170)
        Button3.Name = "Button3"
        Button3.Size = New Size(162, 40)
        Button3.TabIndex = 3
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
        Button2.Location = New Point(0, 130)
        Button2.Name = "Button2"
        Button2.Size = New Size(162, 40)
        Button2.TabIndex = 2
        Button2.Text = "Secciones"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' txtestudiante
        ' 
        txtestudiante.Dock = DockStyle.Top
        txtestudiante.FlatAppearance.BorderSize = 0
        txtestudiante.FlatStyle = FlatStyle.Flat
        txtestudiante.Font = New Font("Yu Gothic UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtestudiante.ForeColor = SystemColors.ControlLightLight
        txtestudiante.Location = New Point(0, 90)
        txtestudiante.Name = "txtestudiante"
        txtestudiante.Size = New Size(162, 40)
        txtestudiante.TabIndex = 0
        txtestudiante.Text = "Estudiantes"
        txtestudiante.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.WhiteSmoke
        Label1.Dock = DockStyle.Top
        Label1.Location = New Point(0, 75)
        Label1.Name = "Label1"
        Label1.Size = New Size(182, 15)
        Label1.TabIndex = 1
        Label1.Text = "___________________________________"
        ' 
        ' PanelLogo
        ' 
        PanelLogo.Controls.Add(Pclogo)
        PanelLogo.Dock = DockStyle.Top
        PanelLogo.Location = New Point(0, 0)
        PanelLogo.Name = "PanelLogo"
        PanelLogo.Size = New Size(162, 75)
        PanelLogo.TabIndex = 0
        ' 
        ' Pclogo
        ' 
        Pclogo.Image = CType(resources.GetObject("Pclogo.Image"), Image)
        Pclogo.Location = New Point(-28, 3)
        Pclogo.Name = "Pclogo"
        Pclogo.Size = New Size(190, 81)
        Pclogo.SizeMode = PictureBoxSizeMode.Zoom
        Pclogo.TabIndex = 0
        Pclogo.TabStop = False
        ' 
        ' PanelApp
        ' 
        PanelApp.BackColor = SystemColors.ButtonHighlight
        PanelApp.Controls.Add(PanelEstudiante)
        PanelApp.Controls.Add(Label2)
        PanelApp.Dock = DockStyle.Fill
        PanelApp.Location = New Point(162, 0)
        PanelApp.Name = "PanelApp"
        PanelApp.Size = New Size(631, 432)
        PanelApp.TabIndex = 1
        ' 
        ' PanelEstudiante
        ' 
        PanelEstudiante.Dock = DockStyle.Fill
        PanelEstudiante.Location = New Point(0, 0)
        PanelEstudiante.Name = "PanelEstudiante"
        PanelEstudiante.Size = New Size(631, 432)
        PanelEstudiante.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.DimGray
        Label2.Image = CType(resources.GetObject("Label2.Image"), Image)
        Label2.Location = New Point(60, 105)
        Label2.Name = "Label2"
        Label2.Size = New Size(333, 65)
        Label2.TabIndex = 0
        Label2.Text = "Bienvenidos/A"
        ' 
        ' Menu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(793, 432)
        Controls.Add(PanelApp)
        Controls.Add(PanelMenu)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Menu"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Menu"
        PanelMenu.ResumeLayout(False)
        PanelMenu.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        PanelLogo.ResumeLayout(False)
        CType(Pclogo, ComponentModel.ISupportInitialize).EndInit()
        PanelApp.ResumeLayout(False)
        PanelApp.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelMenu As Panel
    Friend WithEvents PanelLogo As Panel
    Friend WithEvents PanelApp As Panel
    Friend WithEvents Pclogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtestudiante As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PanelEstudiante As Panel
End Class
