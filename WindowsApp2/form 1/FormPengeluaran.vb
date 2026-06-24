Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormPengeluaran

    ' Deklarasi koneksi MySQL
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")

    ' =======================================================
    ' FUNGSI: MUAT DATA PENGELUARAN KE DATAGRIDVIEW (READ)
    ' =======================================================
    Private Sub MuatDataPengeluaran(Optional FilterDate As Date? = Nothing)
        Dim Adapter As MySqlDataAdapter
        Dim TabelData As New DataTable()
        Dim SQLQuery As String
        Dim cmd As MySqlCommand ' Deklarasi cmd

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()

            ' 1. Query DASAR (TANPA WHERE atau ORDER BY)
            SQLQuery = "SELECT id, Tanggal, Keterangan, Nominal FROM pengeluaran"

            ' 2. Inisialisasi cmd DENGAN query dasar
            cmd = New MySqlCommand(SQLQuery, conn)

            ' 3. Tambahkan filter (WHERE) HANYA JIKA DIPERLUKAN
            If FilterDate.HasValue Then
                ' Tambahkan SPASI di awal string
                cmd.CommandText &= " WHERE MONTH(Tanggal) = @bulan AND YEAR(Tanggal) = @tahun"
                cmd.Parameters.AddWithValue("@bulan", FilterDate.Value.Month)
                cmd.Parameters.AddWithValue("@tahun", FilterDate.Value.Year)
            End If

            ' 4. Tambahkan ORDER BY di AKHIR
            cmd.CommandText &= " ORDER BY Tanggal DESC"

            ' 5. Gunakan cmd yang sudah lengkap dengan query dan parameter
            Adapter = New MySqlDataAdapter(cmd)
            Adapter.Fill(TabelData)

            ' Tampilkan Data di DataGridView (DataGridViewPengeluaran)
            DataGridViewPengeluaran.DataSource = TabelData

            ' Pengaturan DataGrid (Pastikan AutoGenerateColumns = False di Designer)
            DataGridViewPengeluaran.ReadOnly = True
            DataGridViewPengeluaran.AllowUserToAddRows = False ' Set ke False agar baris baru tidak muncul


            ' --- Hitung Total Pengeluaran ---
            Dim totalJumlah As Decimal = 0
            If TabelData.Rows.Count > 0 Then
                For Each row As DataRow In TabelData.Rows
                    If Not IsDBNull(row("Nominal")) Then
                        totalJumlah += Convert.ToDecimal(row("Nominal"))
                    End If
                Next
            End If

            ' Asumsi Label Total Anda bernama LblTotalPengeluaran
            LblTotalPengeluaran.Text = "TOTAL : Rp. " & totalJumlah.ToString("N0").Replace(",", ".")

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pengeluaran: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' EVENT HANDLER NAVIGASI SIDEBAR
    ' =======================================================
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click ' Data Siswa
        Dim frm18 As New FormDataSiswa()
        FormPengeluaran.ActiveForm.Hide()
        frm18.Show()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click ' Pemasukan
        Dim frm19 As New FormPemasukan()
        FormPengeluaran.ActiveForm.Hide()
        frm19.Show()
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click ' Laporan
        Dim frm20 As New Formlaporan()
        FormPengeluaran.ActiveForm.Hide()
        frm20.Show()
    End Sub

    ' =======================================================
    ' EVENT HANDLER FORM LOAD & FILTER
    ' =======================================================
    Private Sub FormPengeluaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 🔴 KODE UNTUK MENAMPILKAN USERNAME LOGIN 🔴
        If Not String.IsNullOrWhiteSpace(FormLOGIN.UserNameDisplay) Then
            ' Ganti LblNamaPengguna.Text dengan nama Label yang benar
            UserNameDisplay.Text = FormLOGIN.UserNameDisplay.ToUpper()
        End If
        ' Tampilkan data bulan ini saat form dibuka
        If FormLOGIN.UserLevel = "kepala sek" Then
            Button6.Visible = False



        End If

        MuatDataPengeluaran(DateTime.Now)
    End Sub

    Private Sub BtnTampilkan_Click(sender As Object, e As EventArgs) Handles BtnTampilkan.Click ' Tombol CARI
        ' Tampilkan data berdasarkan filter tanggal yang dipilih
        MuatDataPengeluaran(DtPckFilterBulan.Value)
    End Sub

    ' =======================================================
    ' EVENT HANDLER FUNGSI CRUD (CREATE, UPDATE, DELETE)
    ' =======================================================

    ' --- CREATE (Tombol Tambah) ---
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click ' Asumsi Button6 = BtnTambah
        Dim frm40 As New Formtambahpengeluaran()

        ' Buka form tambah sebagai dialog (mengunci form ini)
        frm40.ShowDialog()

        ' Setelah form tambah ditutup, refresh tabel
        MuatDataPengeluaran(DtPckFilterBulan.Value)
    End Sub

    ' --- UPDATE (Tombol Edit) ---
    Private Sub Button9_Click(sender As Object, e As EventArgs)  ' Asumsi Button9 = BtnEdit


    End Sub

    Private Sub DataGridViewPengeluaran_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub
End Class