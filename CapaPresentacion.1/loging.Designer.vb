<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class loging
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(loging))
        lbluser = New Label()
        lblpassword = New Label()
        txtuser = New TextBox()
        txtpassword = New TextBox()
        Button1 = New Button()
        Button2 = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lbluser
        ' 
        lbluser.AutoSize = True
        lbluser.Font = New Font("Segoe UI", 12.0F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbluser.Location = New Point(204, 151)
        lbluser.Name = "lbluser"
        lbluser.Size = New Size(81, 21)
        lbluser.TabIndex = 0
        lbluser.Text = "Username"
        ' 
        ' lblpassword
        ' 
        lblpassword.AutoSize = True
        lblpassword.Font = New Font("Segoe UI", 12.0F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblpassword.Location = New Point(204, 199)
        lblpassword.Name = "lblpassword"
        lblpassword.Size = New Size(76, 21)
        lblpassword.TabIndex = 1
        lblpassword.Text = "password"
        ' 
        ' txtuser
        ' 
        txtuser.Location = New Point(337, 149)
        txtuser.Multiline = True
        txtuser.Name = "txtuser"
        txtuser.Size = New Size(129, 23)
        txtuser.TabIndex = 2
        ' 
        ' txtpassword
        ' 
        txtpassword.Location = New Point(337, 201)
        txtpassword.Name = "txtpassword"
        txtpassword.Size = New Size(129, 23)
        txtpassword.TabIndex = 3
        txtpassword.UseSystemPasswordChar = True
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.AppWorkspace
        Button1.Font = New Font("Segoe UI", 12.0F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(343, 268)
        Button1.Name = "Button1"
        Button1.Size = New Size(112, 33)
        Button1.TabIndex = 4
        Button1.Text = "loging"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Silver
        Button2.Font = New Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(655, 406)
        Button2.Name = "Button2"
        Button2.Size = New Size(105, 33)
        Button2.TabIndex = 5
        Button2.Text = "sign up"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(337, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(118, 106)
        PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage
        PictureBox1.TabIndex = 6
        PictureBox1.TabStop = False
        ' 
        ' loging
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(772, 468)
        Controls.Add(PictureBox1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(txtpassword)
        Controls.Add(txtuser)
        Controls.Add(lblpassword)
        Controls.Add(lbluser)
        Name = "loging"
        Text = "loging"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lbluser As Label
    Friend WithEvents lblpassword As Label
    Friend WithEvents txtuser As TextBox
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
