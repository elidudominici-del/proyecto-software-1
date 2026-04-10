<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Usuarios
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
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        Panel1 = New Panel()
        BtnEliminar4 = New Button()
        ChbActivo = New CheckBox()
        BtnActualizar4 = New Button()
        TbxContraseña = New TextBox()
        TbxEamail = New TextBox()
        TbxRollId = New TextBox()
        TbxUsuarioId = New TextBox()
        TbxNombreUsuario = New TextBox()
        BtnAgregar5 = New Button()
        DataGridView1 = New DataGridView()
        DtpDate = New DateTimePicker()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        TabPage2 = New TabPage()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Appearance = TabAppearance.FlatButtons
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(-2, 67)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(887, 453)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(Panel1)
        TabPage1.Location = New Point(4, 27)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(879, 422)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Usuarios"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(BtnEliminar4)
        Panel1.Controls.Add(ChbActivo)
        Panel1.Controls.Add(BtnActualizar4)
        Panel1.Controls.Add(TbxContraseña)
        Panel1.Controls.Add(TbxEamail)
        Panel1.Controls.Add(TbxRollId)
        Panel1.Controls.Add(TbxUsuarioId)
        Panel1.Controls.Add(TbxNombreUsuario)
        Panel1.Controls.Add(BtnAgregar5)
        Panel1.Controls.Add(DataGridView1)
        Panel1.Controls.Add(DtpDate)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(873, 416)
        Panel1.TabIndex = 0
        ' 
        ' BtnEliminar4
        ' 
        BtnEliminar4.Location = New Point(580, 155)
        BtnEliminar4.Name = "BtnEliminar4"
        BtnEliminar4.Size = New Size(102, 34)
        BtnEliminar4.TabIndex = 3
        BtnEliminar4.Text = "Eliminar"
        BtnEliminar4.UseVisualStyleBackColor = True
        ' 
        ' ChbActivo
        ' 
        ChbActivo.AutoSize = True
        ChbActivo.Location = New Point(76, 191)
        ChbActivo.Name = "ChbActivo"
        ChbActivo.Size = New Size(60, 19)
        ChbActivo.TabIndex = 12
        ChbActivo.Text = "Activo"
        ChbActivo.UseVisualStyleBackColor = True
        ' 
        ' BtnActualizar4
        ' 
        BtnActualizar4.Location = New Point(472, 155)
        BtnActualizar4.Name = "BtnActualizar4"
        BtnActualizar4.Size = New Size(102, 34)
        BtnActualizar4.TabIndex = 2
        BtnActualizar4.Text = "Actualizar"
        BtnActualizar4.UseVisualStyleBackColor = True
        ' 
        ' TbxContraseña
        ' 
        TbxContraseña.Location = New Point(104, 162)
        TbxContraseña.Name = "TbxContraseña"
        TbxContraseña.Size = New Size(207, 23)
        TbxContraseña.TabIndex = 11
        ' 
        ' TbxEamail
        ' 
        TbxEamail.Location = New Point(104, 129)
        TbxEamail.Name = "TbxEamail"
        TbxEamail.Size = New Size(207, 23)
        TbxEamail.TabIndex = 10
        ' 
        ' TbxRollId
        ' 
        TbxRollId.Location = New Point(104, 89)
        TbxRollId.Name = "TbxRollId"
        TbxRollId.Size = New Size(207, 23)
        TbxRollId.TabIndex = 9
        ' 
        ' TbxUsuarioId
        ' 
        TbxUsuarioId.Location = New Point(104, 50)
        TbxUsuarioId.Name = "TbxUsuarioId"
        TbxUsuarioId.Size = New Size(207, 23)
        TbxUsuarioId.TabIndex = 8
        ' 
        ' TbxNombreUsuario
        ' 
        TbxNombreUsuario.Location = New Point(127, 15)
        TbxNombreUsuario.Name = "TbxNombreUsuario"
        TbxNombreUsuario.Size = New Size(207, 23)
        TbxNombreUsuario.TabIndex = 7
        ' 
        ' BtnAgregar5
        ' 
        BtnAgregar5.Location = New Point(364, 155)
        BtnAgregar5.Name = "BtnAgregar5"
        BtnAgregar5.Size = New Size(102, 34)
        BtnAgregar5.TabIndex = 4
        BtnAgregar5.Text = "Agregar"
        BtnAgregar5.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(-7, 230)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(887, 248)
        DataGridView1.TabIndex = 6
        ' 
        ' DtpDate
        ' 
        DtpDate.Location = New Point(142, 191)
        DtpDate.Name = "DtpDate"
        DtpDate.Size = New Size(172, 23)
        DtpDate.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(26, 129)
        Label5.Name = "Label5"
        Label5.Size = New Size(36, 15)
        Label5.TabIndex = 4
        Label5.Text = "Email"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(7, 170)
        Label4.Name = "Label4"
        Label4.Size = New Size(67, 15)
        Label4.TabIndex = 3
        Label4.Text = "Contraseña"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(7, 18)
        Label3.Name = "Label3"
        Label3.Size = New Size(114, 15)
        Label3.TabIndex = 2
        Label3.Text = "Nombre de ususario"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(29, 89)
        Label2.Name = "Label2"
        Label2.Size = New Size(41, 15)
        Label2.TabIndex = 1
        Label2.Text = "Roll ID"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(29, 53)
        Label1.Name = "Label1"
        Label1.Size = New Size(60, 15)
        Label1.TabIndex = 0
        Label1.Text = "Usuario Id"
        ' 
        ' TabPage2
        ' 
        TabPage2.Location = New Point(4, 27)
        TabPage2.Name = "TabPage2"
        TabPage2.Size = New Size(879, 422)
        TabPage2.TabIndex = 1
        TabPage2.Text = "roles"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' Usuarios
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(882, 496)
        Controls.Add(TabControl1)
        Name = "Usuarios"
        Text = "Usuario"
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents BtnActualizar4 As Button
    Friend WithEvents BtnEliminar4 As Button
    Friend WithEvents BtnAgregar5 As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DtpDate As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TbxContraseña As TextBox
    Friend WithEvents TbxEamail As TextBox
    Friend WithEvents TbxRollId As TextBox
    Friend WithEvents TbxUsuarioId As TextBox
    Friend WithEvents TbxNombreUsuario As TextBox
    Friend WithEvents ChbActivo As CheckBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TabPage2 As TabPage
End Class
