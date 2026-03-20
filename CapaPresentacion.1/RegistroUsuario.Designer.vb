<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistroUsuario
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
        btnRegistrar = New Button()
        btnVolver = New Button()
        txtNuevoUsuario = New TextBox()
        txtNuevaClave = New TextBox()
        TextBox3 = New TextBox()
        txtConfirmaClave = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' btnRegistrar
        ' 
        btnRegistrar.Location = New Point(143, 290)
        btnRegistrar.Name = "btnRegistrar"
        btnRegistrar.Size = New Size(75, 23)
        btnRegistrar.TabIndex = 0
        btnRegistrar.Text = "REGISTRAR"
        btnRegistrar.UseVisualStyleBackColor = True
        ' 
        ' btnVolver
        ' 
        btnVolver.Location = New Point(268, 290)
        btnVolver.Name = "btnVolver"
        btnVolver.Size = New Size(75, 23)
        btnVolver.TabIndex = 1
        btnVolver.Text = "VOLVER"
        btnVolver.UseVisualStyleBackColor = True
        ' 
        ' txtNuevoUsuario
        ' 
        txtNuevoUsuario.Location = New Point(161, 75)
        txtNuevoUsuario.Name = "txtNuevoUsuario"
        txtNuevoUsuario.Size = New Size(100, 23)
        txtNuevoUsuario.TabIndex = 2
        ' 
        ' txtNuevaClave
        ' 
        txtNuevaClave.Location = New Point(161, 133)
        txtNuevaClave.Name = "txtNuevaClave"
        txtNuevaClave.Size = New Size(100, 23)
        txtNuevaClave.TabIndex = 3
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(32, 446)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(100, 23)
        TextBox3.TabIndex = 4
        ' 
        ' txtConfirmaClave
        ' 
        txtConfirmaClave.Location = New Point(161, 189)
        txtConfirmaClave.Name = "txtConfirmaClave"
        txtConfirmaClave.Size = New Size(100, 23)
        txtConfirmaClave.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(79, 78)
        Label1.Name = "Label1"
        Label1.Size = New Size(47, 15)
        Label1.TabIndex = 6
        Label1.Text = "Usuario"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(79, 136)
        Label2.Name = "Label2"
        Label2.Size = New Size(36, 15)
        Label2.TabIndex = 7
        Label2.Text = "Clave"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(32, 192)
        Label3.Name = "Label3"
        Label3.Size = New Size(110, 15)
        Label3.TabIndex = 8
        Label3.Text = "Confirmacion clave"
        ' 
        ' RegistroUsuario
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonShadow
        ClientSize = New Size(800, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtConfirmaClave)
        Controls.Add(TextBox3)
        Controls.Add(txtNuevaClave)
        Controls.Add(txtNuevoUsuario)
        Controls.Add(btnVolver)
        Controls.Add(btnRegistrar)
        Name = "RegistroUsuario"
        Text = "RegistroUsuario"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnRegistrar As Button
    Friend WithEvents btnVolver As Button
    Friend WithEvents txtNuevoUsuario As TextBox
    Friend WithEvents txtNuevaClave As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents txtConfirmaClave As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
