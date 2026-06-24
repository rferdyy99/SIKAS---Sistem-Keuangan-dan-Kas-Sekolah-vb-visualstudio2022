Imports MySql.Data.MySqlClient

Public Class Formeditpemasukan
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")

    ' Properti Publik untuk menerima data dari FormPemasukan
    Public Property IDTransaksiTerseleksi As Integer      ' PK untuk WHERE clause
    Public Property TanggalMasukTerseleksi As Date
    Public Property SumberDanaTerseleksi As String        ' Tagihan
    Public Property JumlahTerseleksi As Decimal
    Public Property NamaSiswaReferral As String           ' Nama Siswa untuk tampilan

    ' =======================================================
    ' EVENT HANDLER FORM LOAD (MEMUAT DATA YANG DITERIMA)
    ' =======================================================
    Private Sub FormEditPemasukan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' 1. Verifikasi data
        If IDTransaksiTerseleksi = 0 Then
            MessageBox.Show("ID Transaksi tidak ditemukan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        ' 2. Isi kontrol dengan data yang diterima
        TxtIDTransaksi.Text = IDTransaksiTerseleksi.ToString()
        DtPckTanggalMasukEdit.Value = TanggalMasukTerseleksi
        TxtTagihanEdit.Text = SumberDanaTerseleksi
        TxtNominalEdit.Text = JumlahTerseleksi.ToString("N0").Replace(",", "") ' Format angka

        ' Tampilkan nama siswa/sumber dana
        LblNamaSiswa.Text = "Sumber: " & NamaSiswaReferral

        ' Kunci ID agar tidak dapat diubah
        TxtIDTransaksi.ReadOnly = True

        ' Tambahkan kode pengisian ComboBox (jika ada ComboBox) di sini
    End Sub

    ' =======================================================
    ' FUNGSI: LOGIKA UPDATE KE DATABASE
    ' =======================================================
    Private Sub SimpanPerubahan()

        ' 1. Ambil nilai baru dari form
        Dim ID As Integer = Convert.ToInt32(TxtIDTransaksi.Text)
        Dim TanggalBaru As String = DtPckTanggalMasukEdit.Value.ToString("yyyy-MM-dd")
        Dim TagihanBaru As String = TxtTagihanEdit.Text.Trim()
        Dim NominalBaru As Decimal = 0D

        ' Validasi Jumlah
        If Not Decimal.TryParse(TxtNominalEdit.Text.Trim(), NominalBaru) OrElse NominalBaru <= 0 Then
            MessageBox.Show("Nominal harus berupa angka positif.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtNominalEdit.Focus()
            Return
        End If

        ' Validasi Tagihan
        If String.IsNullOrWhiteSpace(TagihanBaru) Then
            MessageBox.Show("Tagihan harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtTagihanEdit.Focus()
            Return
        End If

        Dim cmd As MySqlCommand
        Dim SQLUpdate As String

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' QUERY UPDATE: Update tabel pemasukan berdasarkan Id
            ' Kolom yang diubah: Tanggal_masuk, Pembayaran (yaitu Tagihan), Jumlah (yaitu Nominal)
            SQLUpdate = "UPDATE pemasukan SET Tanggal_masuk = @tanggal, Pembayaran = @tagihan, Jumlah = @nominal WHERE id = @id"

            cmd = New MySqlCommand(SQLUpdate, conn)

            ' Tambahkan Parameter
            cmd.Parameters.AddWithValue("@tanggal", TanggalBaru)
            cmd.Parameters.AddWithValue("@tagihan", TagihanBaru)
            cmd.Parameters.AddWithValue("@nominal", NominalBaru)
            cmd.Parameters.AddWithValue("@id", ID)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Data pemasukan ID " & ID & " berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan perubahan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' EVENT HANDLER TOMBOL
    ' =======================================================

    ' Tombol SIMPAN
    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        SimpanPerubahan()
    End Sub

    ' Tombol BATAL
    Private Sub BtnBatal_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        Me.Close()
    End Sub

    ' Tambahkan event handler lain jika ada


    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub LblNamaSiswa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LblNamaSiswa.SelectedIndexChanged

    End Sub
End Class