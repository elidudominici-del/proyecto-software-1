<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class secciones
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(secciones))
        PanelApp = New Panel()
        PanelEstudiante = New Panel()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        DataGridView1 = New DataGridView()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label5 = New Label()
        Label3 = New Label()
        BtnActualizar = New Button()
        BtnEliminar = New Button()
        BtnGuardar = New Button()
        TabPage2 = New TabPage()
        BtnActualizar1 = New Button()
        BtnEliminar1 = New Button()
        BtnGuardar1 = New Button()
        DataGridView2 = New DataGridView()
        TextBox7 = New TextBox()
        TextBox8 = New TextBox()
        TextBox6 = New TextBox()
        TextBox5 = New TextBox()
        TextBox4 = New TextBox()
        TextBox3 = New TextBox()
        CheckBox1 = New CheckBox()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label4 = New Label()
        Label2 = New Label()
        PanelApp.SuspendLayout()
        PanelEstudiante.SuspendLayout()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PanelApp
        ' 
        PanelApp.BackColor = SystemColors.ButtonHighlight
        PanelApp.Controls.Add(PanelEstudiante)
        PanelApp.Controls.Add(Label2)
        PanelApp.Dock = DockStyle.Fill
        PanelApp.Location = New Point(0, 0)
        PanelApp.Name = "PanelApp"
        PanelApp.Size = New Size(800, 450)
        PanelApp.TabIndex = 3
        ' 
        ' PanelEstudiante
        ' 
        PanelEstudiante.Controls.Add(TabControl1)
        PanelEstudiante.Dock = DockStyle.Fill
        PanelEstudiante.Location = New Point(0, 0)
        PanelEstudiante.Name = "PanelEstudiante"
        PanelEstudiante.Size = New Size(800, 450)
        PanelEstudiante.TabIndex = 1
        ' 
        ' TabControl1
        ' 
        TabControl1.Appearance = TabAppearance.FlatButtons
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(0, 0)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(800, 450)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Controls.Add(TextBox2)
        TabPage1.Controls.Add(TextBox1)
        TabPage1.Controls.Add(Label5)
        TabPage1.Controls.Add(Label3)
        TabPage1.Controls.Add(BtnActualizar)
        TabPage1.Controls.Add(BtnEliminar)
        TabPage1.Controls.Add(BtnGuardar)
        TabPage1.Location = New Point(4, 27)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(792, 419)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Departamentos"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(-172, 183)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        DataGridView1.Size = New Size(911, 240)
        DataGridView1.TabIndex = 15
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(196, 112)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(283, 45)
        TextBox2.TabIndex = 14
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(196, 74)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(283, 23)
        TextBox1.TabIndex = 13
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(121, 128)
        Label5.Name = "Label5"
        Label5.Size = New Size(69, 15)
        Label5.TabIndex = 12
        Label5.Text = "Descripcion"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(139, 77)
        Label3.Name = "Label3"
        Label3.Size = New Size(51, 15)
        Label3.TabIndex = 11
        Label3.Text = "Nombre"
        ' 
        ' BtnActualizar
        ' 
        BtnActualizar.Location = New Point(6, 74)
        BtnActualizar.Name = "BtnActualizar"
        BtnActualizar.Size = New Size(87, 45)
        BtnActualizar.TabIndex = 5
        BtnActualizar.Text = "Actualizar"
        BtnActualizar.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.Location = New Point(6, 128)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(90, 49)
        BtnEliminar.TabIndex = 4
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(3, 16)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(90, 47)
        BtnGuardar.TabIndex = 3
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(BtnActualizar1)
        TabPage2.Controls.Add(BtnEliminar1)
        TabPage2.Controls.Add(BtnGuardar1)
        TabPage2.Controls.Add(DataGridView2)
        TabPage2.Controls.Add(TextBox7)
        TabPage2.Controls.Add(TextBox8)
        TabPage2.Controls.Add(TextBox6)
        TabPage2.Controls.Add(TextBox5)
        TabPage2.Controls.Add(TextBox4)
        TabPage2.Controls.Add(TextBox3)
        TabPage2.Controls.Add(CheckBox1)
        TabPage2.Controls.Add(Label10)
        TabPage2.Controls.Add(Label9)
        TabPage2.Controls.Add(Label8)
        TabPage2.Controls.Add(Label7)
        TabPage2.Controls.Add(Label6)
        TabPage2.Controls.Add(Label4)
        TabPage2.Location = New Point(4, 27)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(792, 419)
        TabPage2.TabIndex = 1
        TabPage2.Text = "secciones"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' BtnActualizar1
        ' 
        BtnActualizar1.Location = New Point(485, 68)
        BtnActualizar1.Name = "BtnActualizar1"
        BtnActualizar1.Size = New Size(87, 45)
        BtnActualizar1.TabIndex = 24
        BtnActualizar1.Text = "Actualizar"
        BtnActualizar1.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminar1
        ' 
        BtnEliminar1.Location = New Point(485, 122)
        BtnEliminar1.Name = "BtnEliminar1"
        BtnEliminar1.Size = New Size(90, 49)
        BtnEliminar1.TabIndex = 23
        BtnEliminar1.Text = "Eliminar"
        BtnEliminar1.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar1
        ' 
        BtnGuardar1.Location = New Point(482, 10)
        BtnGuardar1.Name = "BtnGuardar1"
        BtnGuardar1.Size = New Size(90, 47)
        BtnGuardar1.TabIndex = 22
        BtnGuardar1.Text = "Guardar"
        BtnGuardar1.UseVisualStyleBackColor = True
        ' 
        ' DataGridView2
        ' 
        DataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Location = New Point(-11, 217)
        DataGridView2.Name = "DataGridView2"
        DataGridView2.Size = New Size(744, 206)
        DataGridView2.TabIndex = 21
        ' 
        ' TextBox7
        ' 
        TextBox7.Location = New Point(241, 84)
        TextBox7.Name = "TextBox7"
        TextBox7.Size = New Size(209, 23)
        TextBox7.TabIndex = 20
        ' 
        ' TextBox8
        ' 
        TextBox8.Location = New Point(241, 37)
        TextBox8.Name = "TextBox8"
        TextBox8.Size = New Size(209, 23)
        TextBox8.TabIndex = 19
        ' 
        ' TextBox6
        ' 
        TextBox6.Location = New Point(0, 37)
        TextBox6.Name = "TextBox6"
        TextBox6.Size = New Size(209, 23)
        TextBox6.TabIndex = 17
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(0, 84)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(209, 23)
        TextBox5.TabIndex = 16
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(0, 127)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(209, 23)
        TextBox4.TabIndex = 15
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(0, 175)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(209, 23)
        TextBox3.TabIndex = 14
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(280, 118)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(60, 19)
        CheckBox1.TabIndex = 6
        CheckBox1.Text = "Activo"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(25, 66)
        Label10.Name = "Label10"
        Label10.Size = New Size(47, 15)
        Label10.TabIndex = 5
        Label10.Text = "Materia"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(25, 109)
        Label9.Name = "Label9"
        Label9.Size = New Size(61, 15)
        Label9.TabIndex = 4
        Label9.Text = "Maestro/a"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(25, 157)
        Label8.Name = "Label8"
        Label8.Size = New Size(31, 15)
        Label8.TabIndex = 3
        Label8.Text = "Aula"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(280, 19)
        Label7.Name = "Label7"
        Label7.Size = New Size(48, 15)
        Label7.TabIndex = 2
        Label7.Text = "Periodo"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(280, 63)
        Label6.Name = "Label6"
        Label6.Size = New Size(63, 15)
        Label6.TabIndex = 1
        Label6.Text = "Capacidad"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(25, 19)
        Label4.Name = "Label4"
        Label4.Size = New Size(109, 15)
        Label4.TabIndex = 0
        Label4.Text = "nombre de Seccion"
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
        ' secciones
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(PanelApp)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "secciones"
        Text = "seccionesvb"
        PanelApp.ResumeLayout(False)
        PanelApp.PerformLayout()
        PanelEstudiante.ResumeLayout(False)
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents PanelApp As Panel
    Friend WithEvents PanelEstudiante As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents BtnActualizar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents BtnActualizar1 As Button
    Friend WithEvents BtnEliminar1 As Button
    Friend WithEvents BtnGuardar1 As Button
End Class
