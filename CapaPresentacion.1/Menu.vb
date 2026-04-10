Imports CapaEntidades.CapaEntidades

Public Class Menu

    Private Sub Pclogo_Click(sender As Object, e As EventArgs) Handles Pclogo.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Menu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    ' Esta función abre cualquier formulario dentro de tu Panel
    Public Sub AbrirFormularioEnPanel(ByVal formHijo As Form)
        ' 1. Si ya hay un formulario abierto en el panel, lo cerramos para limpiar el espacio
        If Me.PanelEstudiante.Controls.Count > 0 Then
            Me.PanelEstudiante.Controls.RemoveAt(0)
        End If

        ' 2. Configuramos el nuevo formulario para que no actúe como ventana independiente
        formHijo.TopLevel = False
        formHijo.FormBorderStyle = FormBorderStyle.None ' Le quitamos los bordes
        formHijo.Dock = DockStyle.Fill ' Hacemos que llene todo el panel

        ' 3. Lo agregamos al Panel y lo mostramos
        Me.PanelEstudiante.Controls.Add(formHijo)
        Me.PanelEstudiante.Tag = formHijo
        formHijo.BringToFront()
        formHijo.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles txtestudiante.Click

        AbrirFormularioEnPanel(New Estudiantes())

    End Sub
End Class