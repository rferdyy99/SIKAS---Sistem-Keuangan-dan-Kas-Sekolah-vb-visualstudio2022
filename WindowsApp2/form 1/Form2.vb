Imports MySql.Data.MySqlClient

Public Class Form2


    ' Deklarasi Koneksi MySQL
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")

        ' =======================================================
        ' EVENT HANDLER TOMBOL SIMPAN (INSERT DATA)
        ' =======================================================
        Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click

        ' 1. Ambil Nilai Input
        Dim namaDonatur As String = TxtNama.Text.Trim() ' Nama Donatur/Pemberi
        Dim tanggalMasuk As String = DTanggal.Value.ToString("yyyy-MM-dd") ' Tanggal Masuk
        Dim sumberKeterangan As String = ComboBox1.Text.Trim() ' Sumber/Keterangan Sumbangan
        Dim jumlah As Decimal = 0D

            ' 2. Validasi Input
            If String.IsNullOrWhiteSpace(namaDonatur) OrElse String.IsNullOrWhiteSpace(sumberKeterangan) Then
                MessageBox.Show("Nama Donatur dan Keterangan harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If Not Decimal.TryParse(TxtNom.Text.Trim(), jumlah) OrElse jumlah <= 0 Then
                MessageBox.Show("Jumlah harus berupa angka positif.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtNom.Focus()
                Return
            End If

            ' 3. Eksekusi INSERT SQL
            Dim cmd As MySqlCommand
            Dim SQLInsert As String

            Try
                If conn.State = ConnectionState.Closed Then conn.Open()

                ' QUERY INSERT: NIS diisi NULL (karena bukan siswa)
                SQLInsert = "INSERT INTO pemasukan (NIS, Tanggal_masuk, Pembayaran, Jumlah) VALUES (@nis, @tanggal, @pembayaran, @jumlah)"
                cmd = New MySqlCommand(SQLInsert, conn)

                ' Tambahkan Parameter
                cmd.Parameters.AddWithValue("@nis", DBNull.Value) ' PENTING: NULL karena bukan siswa
                cmd.Parameters.AddWithValue("@tanggal", tanggalMasuk)
                cmd.Parameters.AddWithValue("@pembayaran", sumberKeterangan) ' Kategori Tagihan
                cmd.Parameters.AddWithValue("@jumlah", jumlah)

                cmd.ExecuteNonQuery()

                MessageBox.Show("Sumbangan dari " & namaDonatur & " berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Me.Close() ' Tutup Form setelah sukses (agar FormPemasukan me-refresh tabel)

            Catch ex As Exception
                MessageBox.Show("Gagal menyimpan data sumbangan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If conn.State = ConnectionState.Open Then conn.Close()
            End Try
        End Sub

    ' =======================================================
    ' EVENT HANDLER TOMBOL BATAL
    ' =======================================================


    ' Private Sub Formdanaluar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '     ' Kode inisialisasi lain di sini jika diperlukan
    ' End Sub


    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles Txtnama.TextChanged

    End Sub
End Class