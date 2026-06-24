Public Class FormFront1
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim Login As New FormLOGIN()
        Login.Show()
        Me.Hide()
    End Sub

    Private Sub FormFront1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class