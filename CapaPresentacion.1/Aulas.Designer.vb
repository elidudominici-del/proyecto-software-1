Imports MaterialSkin.Controls

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Aulas
    Inherits MaterialForm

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
        Label1 = New Label()
        Label2 = New Label()
        Label4 = New Label()
        ChkActivo = New CheckBox()
        ChkCapacidad = New NumericUpDown()
        Label3 = New Label()
        TbxAula = New TextBox()
        TbxNombre = New TextBox()
        TbxUbicacion = New TextBox()
        DgbAulas = New DataGridView()
        BtnAgregarAula = New Button()
        BtnActualizarAula = New Button()
        BtnEliminarAula = New Button()
        CType(ChkCapacidad, ComponentModel.ISupportInitialize).BeginInit()
        CType(DgbAulas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(181, 79)
        Label1.Name = "Label1"
        Label1.Size = New Size(47, 15)
        Label1.TabIndex = 0
        Label1.Text = "Id Aula:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(181, 108)
        Label2.Name = "Label2"
        Label2.Size = New Size(54, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nombre:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(462, 74)
        Label4.Name = "Label4"
        Label4.Size = New Size(63, 15)
        Label4.TabIndex = 3
        Label4.Text = "Ubicacion:"
        ' 
        ' ChkActivo
        ' 
        ChkActivo.AutoSize = True
        ChkActivo.Location = New Point(465, 107)
        ChkActivo.Name = "ChkActivo"
        ChkActivo.Size = New Size(60, 19)
        ChkActivo.TabIndex = 4
        ChkActivo.Text = "Activo"
        ChkActivo.UseVisualStyleBackColor = True
        ' 
        ' ChkCapacidad
        ' 
        ChkCapacidad.Location = New Point(260, 135)
        ChkCapacidad.Name = "ChkCapacidad"
        ChkCapacidad.Size = New Size(73, 23)
        ChkCapacidad.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(181, 137)
        Label3.Name = "Label3"
        Label3.Size = New Size(66, 15)
        Label3.TabIndex = 6
        Label3.Text = "Capacidad:"
        ' 
        ' TbxAula
        ' 
        TbxAula.Location = New Point(260, 71)
        TbxAula.Name = "TbxAula"
        TbxAula.Size = New Size(156, 23)
        TbxAula.TabIndex = 7
        ' 
        ' TbxNombre
        ' 
        TbxNombre.Location = New Point(260, 100)
        TbxNombre.Name = "TbxNombre"
        TbxNombre.Size = New Size(156, 23)
        TbxNombre.TabIndex = 8
        ' 
        ' TbxUbicacion
        ' 
        TbxUbicacion.Location = New Point(534, 71)
        TbxUbicacion.Name = "TbxUbicacion"
        TbxUbicacion.Size = New Size(138, 23)
        TbxUbicacion.TabIndex = 9
        ' 
        ' DgbAulas
        ' 
        DgbAulas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgbAulas.Location = New Point(-4, 248)
        DgbAulas.Name = "DgbAulas"
        DgbAulas.Size = New Size(769, 204)
        DgbAulas.TabIndex = 10
        ' 
        ' BtnAgregarAula
        ' 
        BtnAgregarAula.Location = New Point(6, 67)
        BtnAgregarAula.Name = "BtnAgregarAula"
        BtnAgregarAula.Size = New Size(96, 39)
        BtnAgregarAula.TabIndex = 11
        BtnAgregarAula.Text = "Agregar"
        BtnAgregarAula.UseVisualStyleBackColor = True
        ' 
        ' BtnActualizarAula
        ' 
        BtnActualizarAula.Location = New Point(6, 107)
        BtnActualizarAula.Name = "BtnActualizarAula"
        BtnActualizarAula.Size = New Size(96, 39)
        BtnActualizarAula.TabIndex = 12
        BtnActualizarAula.Text = "Actualizar"
        BtnActualizarAula.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminarAula
        ' 
        BtnEliminarAula.Location = New Point(6, 152)
        BtnEliminarAula.Name = "BtnEliminarAula"
        BtnEliminarAula.Size = New Size(96, 39)
        BtnEliminarAula.TabIndex = 13
        BtnEliminarAula.Text = "Eliminar"
        BtnEliminarAula.UseVisualStyleBackColor = True
        ' 
        ' Aulas
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnEliminarAula)
        Controls.Add(BtnActualizarAula)
        Controls.Add(BtnAgregarAula)
        Controls.Add(DgbAulas)
        Controls.Add(TbxUbicacion)
        Controls.Add(TbxNombre)
        Controls.Add(TbxAula)
        Controls.Add(Label3)
        Controls.Add(ChkCapacidad)
        Controls.Add(ChkActivo)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Aulas"
        Text = "Aulas"
        CType(ChkCapacidad, ComponentModel.ISupportInitialize).EndInit()
        CType(DgbAulas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents ChkActivo As CheckBox
    Friend WithEvents ChkCapacidad As NumericUpDown
    Friend WithEvents Label3 As Label
    Friend WithEvents TbxAula As TextBox
    Friend WithEvents TbxNombre As TextBox
    Friend WithEvents TbxUbicacion As TextBox
    Friend WithEvents DgbAulas As DataGridView
    Friend WithEvents BtnAgregarAula As Button
    Friend WithEvents BtnActualizarAula As Button
    Friend WithEvents BtnEliminarAula As Button
End Class
