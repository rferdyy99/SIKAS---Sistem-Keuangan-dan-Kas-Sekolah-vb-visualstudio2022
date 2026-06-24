Imports MySql.Data.MySqlClient
Imports System.Data
Public Class Formtambahpengeluaran
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")


    Private Sub Formtambahpengeluaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        ' 1. Ambil Nilai Input
        Dim tanggalKeluar As String = DtPckTanggal.Value.ToString("yyyy-MM-dd")
        Dim keterangan As String = txtKeterangan.Text.Trim() ' Ganti dengan CmbKeterangan.Text jika ComboBox
        Dim jumlah As Decimal = 0D

        ' 2. Validasi Input
        If String.IsNullOrWhiteSpace(keterangan) Then
            MessageBox.Show("Keterangan harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKeterangan.Focus()
            Return
        End If
        If Not Decimal.TryParse(TxtNominal.Text.Trim(), jumlah) OrElse jumlah <= 0 Then
            MessageBox.Show("Jumlah harus berupa angka positif.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtNominal.Focus()
            Return
        End If

        ' 3. Eksekusi INSERT SQL
        Dim cmd As MySqlCommand
        Dim SQLInsert As String

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' QUERY INSERT (sesuai struktur tabel: Tanggal, Keterangan, Nominal)
            SQLInsert = "INSERT INTO pengeluaran (Tanggal, Keterangan, Nominal) VALUES (@tanggal, @keterangan, @jumlah)"
            cmd = New MySqlCommand(SQLInsert, conn)

            ' Tambahkan Parameter
            cmd.Parameters.AddWithValue("@tanggal", tanggalKeluar)
            cmd.Parameters.AddWithValue("@keterangan", keterangan)
            cmd.Parameters.AddWithValue("@jumlah", jumlah)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Data pengeluaran berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.Close() ' Tutup Form Tambah setelah sukses

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

    End Sub
End Class