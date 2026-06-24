Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormDataSiswa

    ' 1. Deklarasi koneksi MySQL
    ' Dideklarasikan di sini (level Class) agar bisa digunakan oleh semua fungsi
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")

    ' =======================================================
    ' FUNGSI UTAMA: MEMUAT DATA SISWA KE DATAGRIDVIEW
    ' =======================================================

    Private Sub MuatDataSiswa(Optional FilterNIS As String = "")
        Dim Adapter As MySqlDataAdapter
        Dim TabelData As New DataTable()
        Dim SQLQuery As String

        ' Query dasar
        SQLQuery = "SELECT Nama_siswa, CAST(NIS AS CHAR) AS NIS, Kelas, Status FROM data_siswa"

        ' Tambahkan Kriteria Pencarian NIS
        If Not String.IsNullOrWhiteSpace(FilterNIS) Then
            ' Menggunakan NIS untuk pencarian tepat
            SQLQuery &= " WHERE NIS = '" & FilterNIS.Replace("'", "''") & "'"
        End If

        Try
            ' Buka koneksi ke database
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' Buat adapter untuk menjalankan query
            Dim cmd As New MySqlCommand(SQLQuery, conn)
            Adapter = New MySqlDataAdapter(cmd)

            ' Perintahkan Adapter untuk mengisi data ke dalam TabelData
            Adapter.Fill(TabelData)

            ' --- Pengaturan Tampilan DataGridView ---

            ' Asumsi DataGridView Anda bernama DataGridView1
            DataGridView1.AutoGenerateColumns = False
            ' 2. Tampilkan data dari DataTable ke DataGridView
            DataGridView1.DataSource = TabelData

            ' 3. Atur agar kolom pas memenuhi area (menghilangkan area abu-abu)
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' 4. Pengaturan tambahan
            DataGridView1.ReadOnly = True
            DataGridView1.AllowUserToAddRows = False

            ' Pastikan DataGridView sudah memiliki kolom dengan DataPropertyName: Nama_siswa, NIS, Kelas, Status

        Catch ex As Exception
            ' Tangani jika ada error (misal: MySQL mati, tabel tidak ada, dll)
            MessageBox.Show("Gagal memuat data siswa. Error: " & vbCrLf & "Error: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            ' 5. Selalu tutup koneksi
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI BARU: MENAMBAH SISWA BARU (INSERT)
    ' =======================================================
    Private Sub TambahSiswa()
        ' Asumsi nama kontrol untuk penambahan data baru:
        Dim Nama As String = TxtTambahNama.Text.Trim()
        Dim Kelas As String = CmbTambahKelas.Text.Trim() ' Mengambil value dari ComboBox
        Dim NISBaru As String = TxtTambahNIS.Text.Trim()

        ' --- Validasi Input Wajib ---
        If String.IsNullOrWhiteSpace(Nama) OrElse String.IsNullOrWhiteSpace(Kelas) OrElse String.IsNullOrWhiteSpace(NISBaru) Then
            MessageBox.Show("Nama, Kelas, dan NIS harus diisi.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim cmd As MySqlCommand
        Dim SQLInsert As String

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' Query INSERT (Status di database Anda adalah ENUM ('Belum Terbayar', 'Terbayar'))
            ' Kita set default Status adalah 'Belum Terbayar'
            SQLInsert = "INSERT INTO data_siswa (Nama_siswa, NIS, Kelas, Status) VALUES (@nama, @nis, @kelas, 'Belum Terbayar')"

            cmd = New MySqlCommand(SQLInsert, conn)

            ' Tambahkan Parameter untuk Keamanan
            cmd.Parameters.AddWithValue("@nama", Nama)
            cmd.Parameters.AddWithValue("@nis", NISBaru)
            cmd.Parameters.AddWithValue("@kelas", Kelas)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Siswa dengan NIS " & NISBaru & " berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Bersihkan form input setelah berhasil
            TxtTambahNama.Clear()
            ' CmbTambahKelas.SelectedIndex = -1 ' Bersihkan pilihan jika memungkinkan
            TxtTambahNIS.Clear()

            ' Refresh DataGridView
            MuatDataSiswa()

        Catch ex As MySqlException When ex.Number = 1062 ' Error 1062 = Duplicate entry for primary key
            MessageBox.Show("Gagal: NIS " & NISBaru & " sudah terdaftar di database.", "Error Duplikasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menambahkan siswa: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' EVENT HANDLERS (Pemicu Aksi)
    ' =======================================================

    ' --- EVENT SAAT FORM DIBUKA (DI-RUN) ---
    Private Sub FormDataSiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MuatDataSiswa()
        ' Tambahkan kode untuk mengisi CmbTambahKelas jika data kelas dari DB
        ' IsiComboBoxKelas() 
    End Sub

    ' --- EVENT UNTUK TOMBOL CARI NIS ---
    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click ' Asumsi BtnCari adalah tombol kaca pembesar/Cari
        Dim nisCari As String = TxtCariNIS.Text.Trim() ' Asumsi TxtCariNIS adalah kotak teks pencarian NIS

        If String.IsNullOrWhiteSpace(nisCari) Then
            ' Jika kotak cari kosong, tampilkan semua siswa
            MuatDataSiswa()
        Else
            ' Cari siswa berdasarkan NIS yang diinput
            MuatDataSiswa(nisCari)
        End If
    End Sub

    ' --- EVENT UNTUK TOMBOL TAMBAH SISWA ---
    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambahSiswa.Click ' Asumsi BtnTambahSiswa adalah tombol Tambah
        TambahSiswa()
    End Sub

    ' =======================================================
    ' EVENT HANDLERS NAVIGASI (DARI KODE ASLI ANDA)
    ' =======================================================

    Private Sub Label21_Click(sender As Object, e As EventArgs) Handles Label21.Click
        Dim frm20 As New FormMaster()
        FormDataSiswa.ActiveForm.Hide()
        frm20.Show()
    End Sub

    Private Sub Label19_Click(sender As Object, e As EventArgs) Handles Label19.Click
        Dim frm21 As New FormPemasukan()
        FormDataSiswa.ActiveForm.Hide()
        frm21.Show()
    End Sub

    Private Sub Label18_Click(sender As Object, e As EventArgs) Handles Label18.Click
        Dim frm22 As New FormPengeluaran()
        FormDataSiswa.ActiveForm.Hide()
        frm22.Show()
    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click
        Dim frm23 As New Formlaporan()
        FormDataSiswa.ActiveForm.Hide()
        frm23.Show()
    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs) Handles Label17.Click
        Dim frm20 As New FormLOGIN()
        FormDataSiswa.ActiveForm.Hide()
        frm20.Show()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        ' Kosong
    End Sub

    Private Sub BtnEditSiswa_Click(sender As Object, e As EventArgs) Handles BtnEditSiswa.Click
        If DataGridView1.SelectedRows.Count > 0 Then

            ' Ambil data dari baris yang dipilih (baris pertama)
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)

            ' Ambil nilai dari setiap kolom yang diperlukan. 
            ' Gunakan .Cells("NamaKolom").Value.ToString()
            ' Pastikan nama kolom di DataGridView cocok dengan nama kolom database/header Anda.

            Try
                ' Dapatkan data yang akan dikirim
                Dim nisSiswa As String = selectedRow.Cells("NIS").Value.ToString()
                Dim namaSiswa As String = selectedRow.Cells("Nama_siswa").Value.ToString()
                Dim kelasSiswa As String = selectedRow.Cells("Kelas").Value.ToString()
                Dim statusSiswa As String = selectedRow.Cells("Status").Value.ToString() ' Atau kolom Status yang relevan

                ' 1. Buat instance Form Edit
                Dim frmEdit As New FormEdit() ' Nama Form tujuan Anda

                ' 2. Isi properti Form Edit dengan data yang diambil
                ' Anda perlu membuat properti publik di FormEditPemasukan untuk menerima data ini.
                frmEdit.NISTerseleksi = nisSiswa
                frmEdit.NamaTerseleksi = namaSiswa
                frmEdit.KelasTerseleksi = kelasSiswa
                frmEdit.StatusTerseleksi = statusSiswa

                ' 3. Tampilkan Form Edit
                frmEdit.ShowDialog() ' Gunakan ShowDialog agar Form Edit harus ditutup sebelum kembali ke FormDataSiswa

                ' 4. Refresh DataGrid setelah Form Edit ditutup
                MuatDataSiswa()

            Catch ex As Exception
                MessageBox.Show("Gagal mengambil data dari tabel. Pastikan Anda memilih baris yang valid. Error: " & ex.Message, "Error Edit", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        Else
            MessageBox.Show("Silakan pilih satu baris siswa untuk diedit.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

End Class