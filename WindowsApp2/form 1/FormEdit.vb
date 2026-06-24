Imports MySql.Data.MySqlClient

Public Class FormEdit
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")

    ' =======================================================
    ' 1. PROPERTI PUBLIK UNTUK MENERIMA DATA (DARI FormDataSiswa)
    ' =======================================================

    ' Data yang DITERIMA dari Form Induk:
    Public Property NISTerseleksi As String
    Public Property NamaTerseleksi As String
    Public Property KelasTerseleksi As String
    Public Property StatusTerseleksi As String

    ' =======================================================
    ' FUNGSI: LOGIKA UPDATE KE DATABASE
    ' =======================================================
    Private Sub SimpanPerubahan()

        ' 1. Ambil nilai baru dari form
        Dim NISLama As String = TxtNISEdit.Text.Trim() ' NIS (Primary Key) tidak diubah, hanya sebagai kunci
        Dim NamaBaru As String = TxtNamaSiswaEdit.Text.Trim()
        Dim KelasBaru As String = CmbKelasEdit.Text ' Ambil nilai dari ComboBox
        Dim StatusBaru As String = CmbStatusEdit.Text ' Ambil nilai dari ComboBox

        ' Validasi dasar
        If String.IsNullOrWhiteSpace(NamaBaru) OrElse String.IsNullOrWhiteSpace(KelasBaru) Then
            MessageBox.Show("Nama dan Kelas tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim cmd As MySqlCommand
        Dim SQLUpdate As String

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' QUERY UPDATE: Update tabel data_siswa berdasarkan NIS
            SQLUpdate = "UPDATE data_siswa SET Nama_siswa = @nama, Kelas = @kelas, Status = @status WHERE NIS = @nisLama"

            cmd = New MySqlCommand(SQLUpdate, conn)

            ' Tambahkan Parameter
            cmd.Parameters.AddWithValue("@nama", NamaBaru)
            cmd.Parameters.AddWithValue("@kelas", KelasBaru)
            cmd.Parameters.AddWithValue("@status", StatusBaru)
            cmd.Parameters.AddWithValue("@nisLama", NISLama) ' Kunci WHERE clause

            cmd.ExecuteNonQuery()

            MessageBox.Show("Data siswa NIS " & NISLama & " berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Tutup form edit
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan perubahan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        SimpanPerubahan()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub FormEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TxtNamaSiswaEdit.Text = NamaTerseleksi
        TxtNISEdit.Text = NISTerseleksi

        ' Set nilai ComboBox (Asumsi ComboBox di Form Edit sudah terisi datanya)
        CmbKelasEdit.Text = KelasTerseleksi
        CmbStatusEdit.Text = StatusTerseleksi

        ' Kunci NIS agar tidak bisa diubah (karena ia adalah Primary Key)
        TxtNISEdit.ReadOnly = True


    End Sub

    Private Sub TxtNamaSiswaEdit_TextChanged(sender As Object, e As EventArgs) Handles TxtNamaSiswaEdit.TextChanged

    End Sub
End Class