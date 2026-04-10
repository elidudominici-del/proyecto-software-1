Imports CapaEntidades.CapaEntidades

Public Class Bienvenida
    Inherits Form ' Cambiamos MaterialForm por Form estándar de Windows

    Private Sub Bienvenida_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Se eliminó toda la configuración de colores y temas de MaterialSkin

        Label2.Text = "🎓 Bienvenido al Sistema Académico"
        Label2.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(55, 71, 79)

        BtnAulas.BringToFront()
    End Sub

    ' ── Estudiantes ──
    Private Sub BtnEstudiante_Click(sender As Object, e As EventArgs) Handles btnestudiante.Click
        AbrirFormularioEnPanel(New Estudiantes())
    End Sub

    ' ── Notas ──
    Private Sub BtnNota_Click(sender As Object, e As EventArgs) Handles BtnNotas.Click
        AbrirFormularioEnPanel(New Nota())
    End Sub

    ' ── Usuarios ──
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles BtnUsuarios.Click
        AbrirFormularioEnPanel(New Usuarios())
    End Sub

    ' ── Maestros ──
    Private Sub BtnMaestro_Click(sender As Object, e As EventArgs) Handles BtnMaestro.Click
        AbrirFormularioEnPanel(New maestros())
    End Sub

    ' ── Secciones ──
    Private Sub BtnSecciones_Click(sender As Object, e As EventArgs) Handles BtnSecciones.Click
        AbrirFormularioEnPanel(New secciones())
    End Sub

    ' ── Aulas ──
    Private Sub BtnAulas_Click(sender As Object, e As EventArgs) Handles BtnAulas.Click
        AbrirFormularioEnPanel(New Aulas())
    End Sub

    ' ── Método principal ──
    Public Sub AbrirFormularioEnPanel(frm As Form)
        Panel3.Controls.Clear()
        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        Panel3.Controls.Add(frm)
        Panel3.Tag = frm
        frm.Show()
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint
    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs)
    End Sub

    Private Sub BtnMaterias_Click(sender As Object, e As EventArgs) Handles BtnMaterias.Click
        AbrirFormularioEnPanel(New Materias())
    End Sub
End Class