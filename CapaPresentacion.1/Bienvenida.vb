Imports CapaEntidades.CapaEntidades

Public Class Bienvenida
    Private Sub txtestudiante_Click(sender As Object, e As EventArgs) Handles txtestudiante.Click
        ' 1. Preparamos el Menú principal para abrirlo
        Dim menuPrincipal As New Estudiantes() ' O frmMenu, como se llame tu menú oscuro



        ' 3. Mostramos el Menú ya con los estudiantes cargados
        menuPrincipal.Show()

        ' 4. Ocultamos esta pantalla de Bienvenida
        Me.Hide()


    End Sub

    Private Sub Bienvenida_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' 1. Preparamos la nueva ventana de Notas
        Dim ventanaNotas As New Nota()

        ' 2. Mostramos la pantalla de notas
        ventanaNotas.Show()

        ' 3. Ocultamos el menú donde estamos parados
        Me.Hide()
    End Sub
End Class