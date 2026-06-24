Imports Mysqlx.XDevAPI.Common

Public Class FormLOGIN
    Public Shared UserLevel As String = ""
    Public Shared UserNameDisplay As String = ""
    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        Dim usernameInput As String = TxtUsername.Text
        Dim passwordInput As String = TxtPassword.Text

        Dim query As String = "SELECT level FROM login WHERE username=@username AND password=@password"


        Try
            Using conn As New MySql.Data.MySqlClient.MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
                Using cmd As New MySql.Data.MySqlClient.MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", usernameInput)
                    cmd.Parameters.AddWithValue("@password", passwordInput) ' Catatan: Sebaiknya gunakan hashing untuk password!

                    conn.Open()
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        ' Login Sukses! Simpan level pengguna
                        UserLevel = result.ToString()

                        ' 🔴 SIMPAN USERNAME INPUT UNTUK DITAMPILKAN 🔴
                        UserNameDisplay = usernameInput

                        Me.Hide()
                        Dim frmMaster As New FormMaster()
                        frmMaster.Show()
                    Else
                        MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error Koneksi Database: " & ex.Message)
        End Try



    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub FormLOGIN_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
