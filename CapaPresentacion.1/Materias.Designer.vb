<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Materias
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
        TbxMateriaId = New TextBox()
        TbxNombre = New TextBox()
        TbxCodigo = New TextBox()
        TbxCreditos = New TextBox()
        TbxDepartamentoId = New TextBox()
        BtnAgregar = New Button()
        BtnEliminar = New Button()
        BtnActualizar = New Button()
        DgvMaterias = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        CType(DgvMaterias, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TbxMateriaId
        ' 
        TbxMateriaId.Location = New Point(25, 105)
        TbxMateriaId.Name = "TbxMateriaId"
        TbxMateriaId.Size = New Size(100, 23)
        TbxMateriaId.TabIndex = 0
        ' 
        ' TbxNombre
        ' 
        TbxNombre.Location = New Point(25, 165)
        TbxNombre.Name = "TbxNombre"
        TbxNombre.Size = New Size(100, 23)
        TbxNombre.TabIndex = 1
        ' 
        ' TbxCodigo
        ' 
        TbxCodigo.Location = New Point(155, 105)
        TbxCodigo.Name = "TbxCodigo"
        TbxCodigo.Size = New Size(100, 23)
        TbxCodigo.TabIndex = 2
        ' 
        ' TbxCreditos
        ' 
        TbxCreditos.Location = New Point(155, 165)
        TbxCreditos.Name = "TbxCreditos"
        TbxCreditos.Size = New Size(100, 23)
        TbxCreditos.TabIndex = 3
        ' 
        ' TbxDepartamentoId
        ' 
        TbxDepartamentoId.Location = New Point(297, 105)
        TbxDepartamentoId.Name = "TbxDepartamentoId"
        TbxDepartamentoId.Size = New Size(100, 23)
        TbxDepartamentoId.TabIndex = 4
        ' 
        ' BtnAgregar
        ' 
        BtnAgregar.Location = New Point(25, 217)
        BtnAgregar.Name = "BtnAgregar"
        BtnAgregar.Size = New Size(75, 23)
        BtnAgregar.TabIndex = 5
        BtnAgregar.Text = "Agregar"
        BtnAgregar.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.Location = New Point(252, 217)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(75, 23)
        BtnEliminar.TabIndex = 6
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = True
        ' 
        ' BtnActualizar
        ' 
        BtnActualizar.Location = New Point(140, 217)
        BtnActualizar.Name = "BtnActualizar"
        BtnActualizar.Size = New Size(75, 23)
        BtnActualizar.TabIndex = 7
        BtnActualizar.Text = "Actualizar"
        BtnActualizar.UseVisualStyleBackColor = True
        ' 
        ' DgvMaterias
        ' 
        DgvMaterias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvMaterias.Location = New Point(-2, 290)
        DgvMaterias.Name = "DgvMaterias"
        DgvMaterias.Size = New Size(798, 196)
        DgvMaterias.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(39, 87)
        Label1.Name = "Label1"
        Label1.Size = New Size(61, 15)
        Label1.TabIndex = 9
        Label1.Text = "Materia ID"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(49, 147)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 15)
        Label2.TabIndex = 10
        Label2.Text = "Nombre"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(183, 87)
        Label3.Name = "Label3"
        Label3.Size = New Size(46, 15)
        Label3.TabIndex = 11
        Label3.Text = "Codigo"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(183, 147)
        Label4.Name = "Label4"
        Label4.Size = New Size(51, 15)
        Label4.TabIndex = 12
        Label4.Text = "Creditos"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(300, 87)
        Label5.Name = "Label5"
        Label5.Size = New Size(97, 15)
        Label5.TabIndex = 13
        Label5.Text = "Departamento ID"
        ' 
        ' Materias
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 481)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(DgvMaterias)
        Controls.Add(BtnActualizar)
        Controls.Add(BtnEliminar)
        Controls.Add(BtnAgregar)
        Controls.Add(TbxDepartamentoId)
        Controls.Add(TbxCreditos)
        Controls.Add(TbxCodigo)
        Controls.Add(TbxNombre)
        Controls.Add(TbxMateriaId)
        Name = "Materias"
        Text = "Materias"
        CType(DgvMaterias, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TbxMateriaId As TextBox
    Friend WithEvents TbxNombre As TextBox
    Friend WithEvents TbxCodigo As TextBox
    Friend WithEvents TbxCreditos As TextBox
    Friend WithEvents TbxDepartamentoId As TextBox
    Friend WithEvents BtnAgregar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnActualizar As Button
    Friend WithEvents DgvMaterias As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
End Class
