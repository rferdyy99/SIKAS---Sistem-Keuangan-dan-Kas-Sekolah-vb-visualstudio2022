Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormPemasukan

    ' Deklarasi koneksi MySQL dan variabel lainnya
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
    Dim dr As MySqlDataReader
    Dim drTagihan As MySqlDataReader ' Pastikan drTagihan dideklarasikan di sini

    ' =======================================================
    ' KELAS PEMBANTU UNTUK COMBOBOX (HARUS ADA)
    ' =======================================================
    Public Class ComboBoxItem
        Public Property Text As String
        Public Property Value As String
        Public Overrides Function ToString() As String
            Return Text
        End Function
    End Class

    ' =======================================================
    ' FUNGSI: MEMBERSIHKAN FORM INPUT (Mode Reset/Tambah Baru)
    ' =======================================================
    Private Sub BersihkanForm()
        CmbNamaSiswaPemasukan.SelectedIndex = 0
        CmbPembayaran.SelectedIndex = 0
        TxtNominal.Clear()
        BtnTambahPemasukan.Text = "Tambah"
        LblIDTransaksiEdit.Text = ""
        BtnHapus.Visible = True
    End Sub

    ' =======================================================
    ' FUNGSI: MENGISI COMBOBOX NAMA SISWA
    ' =======================================================
    Private Sub IsiComboBoxNamaSiswa()
        Dim cmd As MySqlCommand
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim SQLQuery As String = "SELECT NIS, Nama_siswa FROM data_siswa ORDER BY Nama_siswa"
            cmd = New MySqlCommand(SQLQuery, conn)
            dr = cmd.ExecuteReader()
            CmbNamaSiswaPemasukan.Items.Clear()
            CmbNamaSiswaPemasukan.Items.Add(New ComboBoxItem With {.Text = "Siswa", .Value = ""})
            While dr.Read()
                Dim nisSiswaValue As String = dr.Item("NIS").ToString()
                CmbNamaSiswaPemasukan.Items.Add(New ComboBoxItem With {.Text = dr.GetString("Nama_siswa"), .Value = nisSiswaValue})
            End While
            dr.Close()
            CmbNamaSiswaPemasukan.DisplayMember = "Text"
            CmbNamaSiswaPemasukan.ValueMember = "Value"
            CmbNamaSiswaPemasukan.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Gagal mengisi daftar siswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If dr IsNot Nothing AndAlso Not dr.IsClosed Then dr.Close()
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI: MENGISI COMBOBOX PEMBAYARAN (TAGIHAN)
    ' =======================================================
    Private Sub IsiComboBoxPembayaran()
        Dim cmd As MySqlCommand
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            Dim SQLQuery As String = "SELECT Nama_Tagihan, Nominal FROM Tabel_Tagihan ORDER BY Nama_Tagihan"
            cmd = New MySqlCommand(SQLQuery, conn)
            drTagihan = cmd.ExecuteReader()
            CmbPembayaran.Items.Clear()
            CmbPembayaran.Items.Add(New ComboBoxItem With {.Text = "--- Pilih Jenis Pembayaran ---", .Value = "0"})
            While drTagihan.Read()
                Dim itemTag As String = drTagihan.GetString("Nama_Tagihan") & "|" & drTagihan.GetDecimal("Nominal").ToString("N0").Replace(",", "")
                CmbPembayaran.Items.Add(New ComboBoxItem With {
                    .Text = drTagihan.GetString("Nama_Tagihan"),
                    .Value = itemTag
                })
            End While
            drTagihan.Close()
            CmbPembayaran.DisplayMember = "Text"
            CmbPembayaran.ValueMember = "Value"
            CmbPembayaran.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Gagal mengisi daftar tagihan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If drTagihan IsNot Nothing AndAlso Not drTagihan.IsClosed Then drTagihan.Close()
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI: MEMUAT DATA PEMASUKAN KE DATAGRIDVIEW (READ)
    ' 🔴 (KODE DIPERBAIKI) 🔴
    ' =======================================================
    Private Sub MuatDataPemasukan(Optional FilterDate As Date? = Nothing)
        Dim Adapter As MySqlDataAdapter
        Dim TabelData As New DataTable()
        Dim SQLQuery As String
        Dim cmd As MySqlCommand

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' 1. Query DASAR (TANPA WHERE atau ORDER BY)
            SQLQuery = "SELECT p.id, p.Tanggal_masuk, IFNULL(ds.Nama_siswa, 'Umum') AS Nama, p.Pembayaran AS Tagihan, p.Jumlah AS Nominal " &
                       "FROM pemasukan p LEFT JOIN data_siswa ds ON p.NIS = ds.NIS"

            ' 2. Inisialisasi cmd DENGAN query dasar
            cmd = New MySqlCommand(SQLQuery, conn)

            ' 3. Tambahkan filter (WHERE) HANYA JIKA DIPERLUKAN
            If FilterDate.HasValue Then
                ' Tambahkan SPASI di awal string
                cmd.CommandText &= " WHERE MONTH(p.Tanggal_masuk) = @bulan AND YEAR(p.Tanggal_masuk) = @tahun"
                cmd.Parameters.AddWithValue("@bulan", FilterDate.Value.Month)
                cmd.Parameters.AddWithValue("@tahun", FilterDate.Value.Year)
            End If

            ' 4. Tambahkan ORDER BY di AKHIR
            cmd.CommandText &= " ORDER BY p.Tanggal_masuk DESC"

            ' 5. PERBAIKAN KRITIS: Gunakan 'cmd' (yang berisi parameter) untuk Adapter
            Adapter = New MySqlDataAdapter(cmd)
            Adapter.Fill(TabelData)

            ' Tampilkan Data di DataGridView (DataGridViewPemasukan)
            DataGridViewPemasukan.DataSource = TabelData

            ' (Pastikan DataGridViewPemasukan.AutoGenerateColumns = False di Designer)

            ' Hitung Total Pemasukan
            Dim totalJumlah As Decimal = 0
            For Each row As DataRow In TabelData.Rows
                totalJumlah += Convert.ToDecimal(row("Nominal"))
            Next
            LblTotalPemasukan.Text = "TOTAL : Rp. " & totalJumlah.ToString("N0").Replace(",", ".")

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pemasukan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    ' =======================================================
    ' FUNGSI: LOGIKA INSERT (CREATE) - 🔴 (KODE DIPERBAIKI) 🔴
    ' =======================================================
    Private Sub LakukanInsertPemasukan()
        Dim selectedSiswa As ComboBoxItem = CType(CmbNamaSiswaPemasukan.SelectedItem, ComboBoxItem)
        Dim selectedTagihan As ComboBoxItem = CType(CmbPembayaran.SelectedItem, ComboBoxItem)

        Dim nisSiswa As String = selectedSiswa.Value
        Dim namaTagihan As String = selectedTagihan.Text
        Dim tanggalMasuk As String = DtPckTanggalMasuk.Value.ToString("yyyy-MM-dd")
        Dim jumlah As Decimal = 0D

        If CmbPembayaran.SelectedIndex = 0 Then
            MessageBox.Show("Silakan pilih jenis Tagihan (Pembayaran).", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not Decimal.TryParse(TxtNominal.Text.Trim(), jumlah) OrElse jumlah <= 0 Then
            MessageBox.Show("Nominal (Jumlah) harus berupa angka positif.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtNominal.Focus()
            Return
        End If

        Dim cmd As MySqlCommand
        Dim SQLInsert As String
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            SQLInsert = "INSERT INTO pemasukan (NIS, Tanggal_masuk, Pembayaran, Jumlah) VALUES (@nis, @tanggal, @pembayaran, @jumlah)"
            cmd = New MySqlCommand(SQLInsert, conn)

            If String.IsNullOrWhiteSpace(nisSiswa) Then
                cmd.Parameters.AddWithValue("@nis", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@nis", nisSiswa)
            End If

            cmd.Parameters.AddWithValue("@tanggal", tanggalMasuk)
            cmd.Parameters.AddWithValue("@pembayaran", namaTagihan)
            cmd.Parameters.AddWithValue("@jumlah", jumlah)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Data pemasukan berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' --- PANGGIL REFRESH DAN BERSIHKAN ---
            BersihkanForm()
            MuatDataPemasukan()

        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan data pemasukan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI: LOGIKA UPDATE (EDIT)
    ' =======================================================
    Private Sub LakukanUpdatePemasukan()
        Dim IDToUpdate As Integer = Convert.ToInt32(LblIDTransaksiEdit.Text)
        Dim selectedSiswa As ComboBoxItem = CType(CmbNamaSiswaPemasukan.SelectedItem, ComboBoxItem)
        Dim nisSiswa As Object = DBNull.Value
        If Not String.IsNullOrWhiteSpace(selectedSiswa.Value) Then nisSiswa = selectedSiswa.Value

        Dim tanggalBaru As String = DtPckTanggalMasuk.Value.ToString("yyyy-MM-dd")
        Dim tagihanBaru As String = CmbPembayaran.Text
        Dim nominalBaru As Decimal = 0D

        If Not Decimal.TryParse(TxtNominal.Text.Trim(), nominalBaru) OrElse nominalBaru <= 0 Then
            MessageBox.Show("Nominal harus valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim cmd As MySqlCommand
        Dim SQLUpdate As String
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            SQLUpdate = "UPDATE pemasukan SET Tanggal_masuk = @tanggal, Pembayaran = @tagihan, Jumlah = @nominal, NIS = @nis WHERE id = @id"
            cmd = New MySqlCommand(SQLUpdate, conn)
            cmd.Parameters.AddWithValue("@tanggal", tanggalBaru)
            cmd.Parameters.AddWithValue("@tagihan", tagihanBaru)
            cmd.Parameters.AddWithValue("@nominal", nominalBaru)
            cmd.Parameters.AddWithValue("@nis", nisSiswa)
            cmd.Parameters.AddWithValue("@id", IDToUpdate)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data ID " & IDToUpdate & " berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' --- PANGGIL REFRESH DAN BERSIHKAN ---
            BersihkanForm()
            MuatDataPemasukan()

        Catch ex As Exception
            MessageBox.Show("Gagal mengupdate data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI PEMBANTU: MEMUAT DATA DARI GRID KE INPUT PANEL (Mode Edit)
    ' =======================================================
    Private Sub MuatDataKeInput(row As DataGridViewRow)
        Dim nisValue As String = ""
        Using connTemp As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
            Using cmdTemp As New MySqlCommand("SELECT NIS FROM pemasukan WHERE id = @id", connTemp)
                cmdTemp.Parameters.AddWithValue("@id", Convert.ToInt32(row.Cells("id").Value))
                connTemp.Open()
                Dim result = cmdTemp.ExecuteScalar()
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    nisValue = result.ToString()
                End If
            End Using
        End Using

        For i As Integer = 0 To CmbNamaSiswaPemasukan.Items.Count - 1
            Dim item As ComboBoxItem = TryCast(CmbNamaSiswaPemasukan.Items(i), ComboBoxItem)
            If item IsNot Nothing AndAlso item.Value = nisValue Then
                CmbNamaSiswaPemasukan.SelectedIndex = i
                Exit For
            End If
        Next

        DtPckTanggalMasuk.Value = Convert.ToDateTime(row.Cells("Tanggal_masuk").Value)
        CmbPembayaran.Text = row.Cells("Tagihan").Value.ToString()
        TxtNominal.Text = row.Cells("Nominal").Value.ToString()
        LblIDTransaksiEdit.Text = row.Cells("id").Value.ToString()
        BtnTambahPemasukan.Text = "Simpan Perubahan"
        BtnHapus.Visible = True
    End Sub

    ' =======================================================
    ' EVENT HANDLER FORM LOAD & AUTO-FILL
    ' =======================================================
    Private Sub FormPemasukan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 🔴 KODE UNTUK MENAMPILKAN USERNAME LOGIN 🔴
        If Not String.IsNullOrWhiteSpace(FormLOGIN.UserNameDisplay) Then
            ' Ganti LblNamaPengguna.Text dengan nama Label yang benar
            UserNameDisplay.Text = FormLOGIN.UserNameDisplay.ToUpper()
        End If
        ' 2. Lakukan Pengecekan Level
        ' Cek level pengguna yang tersimpan di FormLOGIN
        If FormLOGIN.UserLevel = "kepala sek" Then
            ' 1. Sembunyikan/Disable tombol Tambah, Edit, Hapus
            Button1.Visible = False ' atau BtnTambah.Enabled = False
            BtnEdit.Visible = False
            BtnHapus.Visible = False
            BtnTambahPemasukan.Visible = False


            ' 2. Jika ada area input, buat menjadi read-only
            ' TxtJumlahPemasukan.ReadOnly = True 

        End If
        IsiComboBoxNamaSiswa()
        IsiComboBoxPembayaran()
        MuatDataPemasukan(DateTime.Now)
    End Sub

    Private Sub CmbPembayaran_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbPembayaran.SelectedIndexChanged
        If CmbPembayaran.SelectedItem IsNot Nothing AndAlso CmbPembayaran.SelectedIndex > 0 Then
            Dim selectedItem As ComboBoxItem = CType(CmbPembayaran.SelectedItem, ComboBoxItem)
            Dim itemValue As String = selectedItem.Value
            Dim parts As String() = itemValue.Split("|"c)
            If parts.Length = 2 Then
                TxtNominal.Text = parts(1)
            Else
                TxtNominal.Clear()
            End If
        Else
            TxtNominal.Clear()
        End If
    End Sub

    ' =======================================================
    ' EVENT HANDLER DISPATCHER & NAVIGASI
    ' =======================================================
    Private Sub BtnTambahPemasukan_Click(sender As Object, e As EventArgs) Handles BtnTambahPemasukan.Click
        If BtnTambahPemasukan.Text = "Simpan Perubahan" Then
            LakukanUpdatePemasukan()
        Else
            LakukanInsertPemasukan()
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click
        If DataGridViewPemasukan.SelectedRows.Count = 0 Then
            MessageBox.Show("Silakan pilih satu baris transaksi untuk diedit.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim selectedRow As DataGridViewRow = DataGridViewPemasukan.SelectedRows(0)
        Try
            MuatDataKeInput(selectedRow)
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data ke panel edit: " & ex.Message, "Error Edit", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click ' Dashboard
        Dim frm5 As New FormMaster()
        FormPemasukan.ActiveForm.Hide()
        frm5.Show()
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click ' Data Siswa
        Dim frm6 As New FormDataSiswa()
        FormPemasukan.ActiveForm.Hide()
        frm6.Show()
    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click ' Pengeluaran
        Dim frm7 As New FormPengeluaran()
        FormPemasukan.ActiveForm.Hide()
        frm7.Show()
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click ' Laporan
        Dim frm8 As New Formlaporan()
        FormPemasukan.ActiveForm.Hide()
        frm8.Show()

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click ' Logout
        Dim frm10 As New FormLOGIN()
        FormPemasukan.ActiveForm.Hide()
        frm10.Show()
        MuatDataPemasukan()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click  ' Tombol Tambah Dana Luar
        Dim frm17 As New Form2()
        frm17.ShowDialog()
        MuatDataPemasukan()
    End Sub

    Private Sub DataGridViewPemasukan_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPemasukan.CellContentClick
    End Sub

    Private Sub CmbNamaSiswaPemasukan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNamaSiswaPemasukan.SelectedIndexChanged
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If DataGridViewPemasukan.SelectedRows.Count = 0 Then
            MessageBox.Show("Silakan pilih satu baris transaksi untuk dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim selectedRow As DataGridViewRow = DataGridViewPemasukan.SelectedRows(0)
        Dim IDHapus As Integer = Convert.ToInt32(selectedRow.Cells("id").Value)
        Dim Konfirmasi As DialogResult = MessageBox.Show("Anda yakin ingin menghapus transaksi ID " & IDHapus & "? Tindakan ini tidak dapat dibatalkan.",
                                                      "Konfirmasi Hapus Data", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If Konfirmasi = DialogResult.Yes Then
            Dim cmd As MySqlCommand
            Dim SQLDelete As String
            Try
                If conn.State = ConnectionState.Closed Then conn.Open()
                SQLDelete = "DELETE FROM pemasukan WHERE id = @idHapus"
                cmd = New MySqlCommand(SQLDelete, conn)
                cmd.Parameters.AddWithValue("@idHapus", IDHapus)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Data ID " & IDHapus & " berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                BersihkanForm()
                MuatDataPemasukan()
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If conn.State = ConnectionState.Open Then conn.Close()
            End Try
        End If
    End Sub

    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        MuatDataPemasukan(DtPckFilterBulan.Value)
    End Sub
End Class