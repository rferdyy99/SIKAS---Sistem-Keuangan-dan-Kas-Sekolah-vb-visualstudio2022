Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.IO            ' Untuk Export CSV
Imports System.Globalization ' Untuk format mata uang
Imports iTextSharp.text      ' Untuk PDF
Imports iTextSharp.text.pdf  ' Untuk PDF

Public Class Formlaporan

    ' Deklarasi Koneksi MySQL
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")

    ' =======================================================
    ' FUNGSI 1: MEMUAT LAPORAN PEMASUKAN (TABEL KIRI)
    ' =======================================================
    Private Sub MuatLaporanPemasukan(selectedDate As DateTime)
        Dim Adapter As MySqlDataAdapter
        Dim TabelData As New DataTable()
        Dim SQLQuery As String
        Dim cmd As MySqlCommand

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            SQLQuery = "SELECT p.id, p.Tanggal_masuk, IFNULL(ds.Nama_siswa, 'Umum') AS Nama, p.Pembayaran AS Tagihan, p.Jumlah AS Nominal " &
                       "FROM pemasukan p LEFT JOIN data_siswa ds ON p.NIS = ds.NIS"
            cmd = New MySqlCommand(SQLQuery, conn)
            cmd.CommandText &= " WHERE MONTH(p.Tanggal_masuk) = @bulan AND YEAR(p.Tanggal_masuk) = @tahun"
            cmd.Parameters.AddWithValue("@bulan", selectedDate.Month)
            cmd.Parameters.AddWithValue("@tahun", selectedDate.Year)
            cmd.CommandText &= " ORDER BY p.Tanggal_masuk DESC"
            Adapter = New MySqlDataAdapter(cmd)
            Adapter.Fill(TabelData)

            ' 🔴 Pastikan nama DataGridView KIRI Anda benar
            DataGridViewPemasukan.DataSource = TabelData

        Catch ex As Exception
            MessageBox.Show("Gagal memuat Laporan Pemasukan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI 2: MEMUAT LAPORAN PENGELUARAN (TABEL KANAN)
    ' =======================================================
    Private Sub MuatLaporanPengeluaran(selectedDate As DateTime)
        Dim Adapter As MySqlDataAdapter
        Dim TabelData As New DataTable()
        Dim SQLQuery As String
        Dim cmd As MySqlCommand

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            SQLQuery = "SELECT id, Tanggal, Keterangan, Nominal FROM pengeluaran"
            cmd = New MySqlCommand(SQLQuery, conn)
            cmd.CommandText &= " WHERE MONTH(Tanggal) = @bulan AND YEAR(Tanggal) = @tahun"
            cmd.Parameters.AddWithValue("@bulan", selectedDate.Month)
            cmd.Parameters.AddWithValue("@tahun", selectedDate.Year)
            cmd.CommandText &= " ORDER BY Tanggal DESC"
            Adapter = New MySqlDataAdapter(cmd)
            Adapter.Fill(TabelData)

            ' 🔴 Pastikan nama DataGridView KANAN Anda benar
            DataGridViewPengeluaran.DataSource = TabelData

        Catch ex As Exception
            MessageBox.Show("Gagal memuat Laporan Pengeluaran: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' =======================================================
    ' EVENT HANDLER NAVIGASI SIDEBAR
    ' =======================================================
    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
    End Sub
    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        Dim frm12 As New FormMaster()
        Formlaporan.ActiveForm.Hide()
        frm12.Show()
    End Sub
    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
        Dim frm13 As New FormDataSiswa()
        Formlaporan.ActiveForm.Hide()
        frm13.Show()
    End Sub
    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        Dim frm14 As New FormPemasukan()
        Formlaporan.ActiveForm.Hide()
        frm14.Show()
    End Sub
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        Dim frm15 As New FormPengeluaran()
        Formlaporan.ActiveForm.Hide()
        frm15.Show()
    End Sub
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Dim frm16 As New FormLOGIN()
        Formlaporan.ActiveForm.Hide()
        frm16.Show()
    End Sub

    ' =======================================================
    ' EVENT HANDLER TOMBOL
    ' =======================================================
    Private Sub Formlaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim tanggalHariIni = DateTime.Now
        MuatLaporanPemasukan(tanggalHariIni)
        MuatLaporanPengeluaran(tanggalHariIni)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click ' Tombol Tampilkan Data
        Dim tanggalDipilih = DtPckPilihBulan.Value
        MuatLaporanPemasukan(tanggalDipilih)
        MuatLaporanPengeluaran(tanggalDipilih)
    End Sub

    ' --- 🔴 PERBAIKAN TOMBOL EXPORT (Button7_Click) 🔴 ---
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

        Dim selectedDate = DtPckPilihBulan.Value

        Using sfd As New SaveFileDialog()
            sfd.Filter = "File PDF (*.pdf)|*.pdf|File CSV (*.csv)|*.csv"
            sfd.FileName = "Laporan_Gabungan_" & selectedDate.ToString("yyyyMM")

            If sfd.ShowDialog() = DialogResult.OK Then

                Dim dtGabungan As DataTable = GetCombinedDataTable(selectedDate) ' Panggil fungsi helper
                If dtGabungan.Rows.Count = 0 Then
                    MessageBox.Show("Tidak ada data untuk diunduh.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim extension As String = Path.GetExtension(sfd.FileName).ToLower()

                If extension = ".csv" Then
                    ExportToCsv(dtGabungan, sfd.FileName)
                    MessageBox.Show("Laporan CSV berhasil diunduh!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ElseIf extension = ".pdf" Then
                    ExportToPdf(dtGabungan, sfd.FileName)
                    MessageBox.Show("Laporan PDF berhasil diunduh!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Using
    End Sub ' <-- AKHIR DARI Button7_Click

    ' =======================================================
    ' FUNGSI HELPER (DIPINDAHKAN KE DALAM CLASS)
    ' =======================================================

    ' --- Fungsi: Mengambil Data Gabungan HANYA untuk Export ---
    Private Function GetCombinedDataTable(selectedDate As DateTime) As DataTable
        Dim Adapter As MySqlDataAdapter
        Dim TabelData As New DataTable()
        Dim SQLQuery As String
        Dim cmd As MySqlCommand

        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            SQLQuery = " SELECT * FROM ( " &
                       "   SELECT Tanggal_masuk AS Tanggal, Pembayaran AS Keterangan, Jumlah AS Pemasukan, 0 AS Pengeluaran " &
                       "   FROM pemasukan " &
                       "   UNION ALL " &
                       "   SELECT Tanggal AS Tanggal, Keterangan, 0 AS Pemasukan, Nominal AS Pengeluaran " &
                       "   FROM pengeluaran " &
                       " ) AS T_GABUNGAN"
            SQLQuery &= " WHERE MONTH(Tanggal) = @bulan AND YEAR(Tanggal) = @tahun"
            SQLQuery &= " ORDER BY Tanggal ASC"
            cmd = New MySqlCommand(SQLQuery, conn)
            cmd.Parameters.AddWithValue("@bulan", selectedDate.Month)
            cmd.Parameters.AddWithValue("@tahun", selectedDate.Year)
            Adapter = New MySqlDataAdapter(cmd)
            Adapter.Fill(TabelData)
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data gabungan untuk export: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        Return TabelData
    End Function

    ' --- Fungsi Export CSV (Menerima DataTable) ---
    Private Sub ExportToCsv(ByVal dt As DataTable, ByVal filename As String)
        Dim writer As New System.IO.StreamWriter(filename)
        Dim headers As New List(Of String)
        For Each column As DataColumn In dt.Columns
            headers.Add(column.ColumnName)
        Next
        writer.WriteLine(String.Join(",", headers))
        For Each row As DataRow In dt.Rows
            Dim cells As New List(Of String)
            For Each item In row.ItemArray
                cells.Add(If(item IsNot Nothing, """" & item.ToString().Replace("""", """""") & """", ""))
            Next
            writer.WriteLine(String.Join(",", cells))
        Next
        writer.Close()
    End Sub

    ' --- Fungsi Export PDF (Menerima DataTable) ---
    Private Sub ExportToPdf(ByVal dt As DataTable, ByVal filename As String)
        Dim doc As New Document(PageSize.A4.Rotate(), 10, 10, 10, 10) ' Lanskap
        Try
            PdfWriter.GetInstance(doc, New FileStream(filename, FileMode.Create))
            doc.Open()
            Dim pdfTable As New PdfPTable(dt.Columns.Count)
            pdfTable.WidthPercentage = 100
            For Each col As DataColumn In dt.Columns
                Dim cell As New PdfPCell(New Phrase(col.ColumnName))
                cell.BackgroundColor = BaseColor.LIGHT_GRAY
                pdfTable.AddCell(cell)
            Next
            For Each row As DataRow In dt.Rows
                For Each item In row.ItemArray
                    pdfTable.AddCell(New Phrase(item.ToString()))
                Next
            Next
            doc.Add(pdfTable)
        Catch ex As Exception
            MessageBox.Show("Gagal membuat PDF: " & ex.Message, "Error PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            doc.Close()
        End Try
    End Sub

End Class