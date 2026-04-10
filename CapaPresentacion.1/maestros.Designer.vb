<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class maestros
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(maestros))
        PanelEstudiante = New Panel()
        DataGridView1 = New DataGridView()
        CheckBox1 = New CheckBox()
        ComboBox2 = New ComboBox()
        ComboBox1 = New ComboBox()
        TextBox5 = New TextBox()
        TextBox7 = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        TextBox4 = New TextBox()
        TextBox3 = New TextBox()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        BtnActualizar = New Button()
        BtnEliminar = New Button()
        BtnGuardar = New Button()
        PanelApp = New Panel()
        Label2 = New Label()
        PanelEstudiante.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        PanelApp.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelEstudiante
        ' 
        PanelEstudiante.Controls.Add(DataGridView1)
        PanelEstudiante.Controls.Add(CheckBox1)
        PanelEstudiante.Controls.Add(ComboBox2)
        PanelEstudiante.Controls.Add(ComboBox1)
        PanelEstudiante.Controls.Add(TextBox5)
        PanelEstudiante.Controls.Add(TextBox7)
        PanelEstudiante.Controls.Add(Label7)
        PanelEstudiante.Controls.Add(Label8)
        PanelEstudiante.Controls.Add(Label9)
        PanelEstudiante.Controls.Add(Label10)
        PanelEstudiante.Controls.Add(TextBox4)
        PanelEstudiante.Controls.Add(TextBox3)
        PanelEstudiante.Controls.Add(TextBox2)
        PanelEstudiante.Controls.Add(TextBox1)
        PanelEstudiante.Controls.Add(Label6)
        PanelEstudiante.Controls.Add(Label5)
        PanelEstudiante.Controls.Add(Label4)
        PanelEstudiante.Controls.Add(Label3)
        PanelEstudiante.Controls.Add(BtnActualizar)
        PanelEstudiante.Controls.Add(BtnEliminar)
        PanelEstudiante.Controls.Add(BtnGuardar)
        PanelEstudiante.Dock = DockStyle.Fill
        PanelEstudiante.Location = New Point(0, 0)
        PanelEstudiante.Name = "PanelEstudiante"
        PanelEstudiante.Size = New Size(800, 450)
        PanelEstudiante.TabIndex = 1
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(0, 173)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(739, 275)
        DataGridView1.TabIndex = 22
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(307, 147)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(60, 19)
        CheckBox1.TabIndex = 21
        CheckBox1.Text = "Activo"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(371, 84)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(121, 23)
        ComboBox2.TabIndex = 20
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(371, 22)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 23)
        ComboBox1.TabIndex = 19
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(371, 51)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(121, 23)
        TextBox5.TabIndex = 18
        ' 
        ' TextBox7
        ' 
        TextBox7.Location = New Point(371, 108)
        TextBox7.Name = "TextBox7"
        TextBox7.Size = New Size(121, 23)
        TextBox7.TabIndex = 16
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(284, 111)
        Label7.Name = "Label7"
        Label7.Size = New Size(83, 15)
        Label7.TabIndex = 14
        Label7.Text = "Departamento"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(307, 53)
        Label8.Name = "Label8"
        Label8.Size = New Size(41, 15)
        Label8.TabIndex = 13
        Label8.Text = "E-mail"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(307, 83)
        Label9.Name = "Label9"
        Label9.Size = New Size(46, 15)
        Label9.TabIndex = 12
        Label9.Text = "Ingreso"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(295, 22)
        Label10.Name = "Label10"
        Label10.Size = New Size(72, 15)
        Label10.TabIndex = 11
        Label10.Text = "Especialidad"
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(172, 46)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(100, 23)
        TextBox4.TabIndex = 10
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(172, 75)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(100, 23)
        TextBox3.TabIndex = 9
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(172, 103)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(100, 23)
        TextBox2.TabIndex = 8
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(172, 17)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(100, 23)
        TextBox1.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(106, 106)
        Label6.Name = "Label6"
        Label6.Size = New Size(53, 15)
        Label6.TabIndex = 6
        Label6.Text = "Telefono"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(108, 42)
        Label5.Name = "Label5"
        Label5.Size = New Size(51, 15)
        Label5.TabIndex = 5
        Label5.Text = "Apellido"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(108, 75)
        Label4.Name = "Label4"
        Label4.Size = New Size(44, 15)
        Label4.TabIndex = 4
        Label4.Text = "Cedula"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(108, 13)
        Label3.Name = "Label3"
        Label3.Size = New Size(51, 15)
        Label3.TabIndex = 3
        Label3.Text = "Nombre"
        ' 
        ' BtnActualizar
        ' 
        BtnActualizar.Location = New Point(4, 42)
        BtnActualizar.Name = "BtnActualizar"
        BtnActualizar.Size = New Size(87, 29)
        BtnActualizar.TabIndex = 2
        BtnActualizar.Text = "Actualizar"
        BtnActualizar.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.Location = New Point(4, 75)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(87, 31)
        BtnEliminar.TabIndex = 1
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(4, 4)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(87, 32)
        BtnGuardar.TabIndex = 0
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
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
        ' maestros
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(PanelApp)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "maestros"
        Text = "maestros"
        PanelEstudiante.ResumeLayout(False)
        PanelEstudiante.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        PanelApp.ResumeLayout(False)
        PanelApp.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelEstudiante As Panel
    Friend WithEvents PanelApp As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnActualizar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents DataGridView1 As DataGridView
End Class
