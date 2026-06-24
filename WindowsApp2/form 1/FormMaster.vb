Imports Org.BouncyCastle.Asn1
Imports System.Windows.Forms.DataVisualization.Charting
Imports MySql.Data.MySqlClient
Imports System.Data
Public Class FormMaster
    Private Sub MuatDataKartu(FilterDate As Date?)
        Dim totalPemasukan As Decimal = 0
        Dim totalPengeluaran As Decimal = 0

        Try
            ' 1. Ambil Total Pemasukan
            Using conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
                Dim SQLPemasukan As String = "SELECT SUM(Jumlah) FROM pemasukan"
                If FilterDate.HasValue Then
                    SQLPemasukan &= " WHERE MONTH(Tanggal_masuk) = @bulan AND YEAR(Tanggal_masuk) = @tahun"
                End If

                Using cmd As New MySqlCommand(SQLPemasukan, conn)
                    If FilterDate.HasValue Then
                        cmd.Parameters.AddWithValue("@bulan", FilterDate.Value.Month)
                        cmd.Parameters.AddWithValue("@tahun", FilterDate.Value.Year)
                    End If
                    conn.Open()
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        totalPemasukan = Convert.ToDecimal(result)
                    End If
                End Using
            End Using ' Koneksi Pemasukan ditutup

            ' 2. Ambil Total Pengeluaran
            Using conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
                Dim SQLPengeluaran As String = "SELECT SUM(Nominal) FROM pengeluaran"
                If FilterDate.HasValue Then
                    SQLPengeluaran &= " WHERE MONTH(Tanggal) = @bulan AND YEAR(Tanggal) = @tahun"
                End If

                Using cmd As New MySqlCommand(SQLPengeluaran, conn)
                    If FilterDate.HasValue Then
                        cmd.Parameters.AddWithValue("@bulan", FilterDate.Value.Month)
                        cmd.Parameters.AddWithValue("@tahun", FilterDate.Value.Year)
                    End If
                    conn.Open()
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        totalPengeluaran = Convert.ToDecimal(result)
                    End If
                End Using
            End Using ' Koneksi Pengeluaran ditutup

            ' 3. Tampilkan ke Label
            LblJumlahPemasukan.Text = totalPemasukan.ToString("N0").Replace(",", ".") & " Rp"
            LblJumlahPengeluaran.Text = totalPengeluaran.ToString("N0").Replace(",", ".") & " Rp"
            LblUangSekarang.Text = (totalPemasukan - totalPengeluaran).ToString("N0").Replace(",", ".") & " Rp"

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data kartu: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI: MEMUAT GRAFIK BATANG (TREN PEMASUKAN)
    ' =======================================================
    Private Sub MuatGrafikBar(FilterDate As Date?)
        ChartBar.Series.Clear()
        ChartBar.Titles.Clear()
        ChartBar.Titles.Add("Grafik Pemasukan")

        Dim seriesPemasukan As New Series("Pemasukan")
        seriesPemasukan.ChartType = SeriesChartType.Column

        ' Query untuk mengambil total pemasukan per TANGGAL (untuk bulan yang dipilih)
        Dim SQLQuery As String = "SELECT DAY(Tanggal_masuk) AS Hari, SUM(Jumlah) AS Total " &
                             "FROM pemasukan " &
                             "WHERE MONTH(Tanggal_masuk) = @bulan AND YEAR(Tanggal_masuk) = @tahun " &
                             "GROUP BY DAY(Tanggal_masuk) " &
                             "ORDER BY Hari"

        Try
            Using conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
                Using cmd As New MySqlCommand(SQLQuery, conn)
                    If FilterDate.HasValue Then
                        cmd.Parameters.AddWithValue("@bulan", FilterDate.Value.Month)
                        cmd.Parameters.AddWithValue("@tahun", FilterDate.Value.Year)
                    Else
                        cmd.Parameters.AddWithValue("@bulan", DateTime.Now.Month)
                        cmd.Parameters.AddWithValue("@tahun", DateTime.Now.Year)
                    End If

                    conn.Open()
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            seriesPemasukan.Points.AddXY("Tgl " & dr.GetInt32("Hari").ToString(), dr.GetDouble("Total"))
                        End While
                    End Using
                End Using
            End Using

            ChartBar.Series.Add(seriesPemasukan)

        Catch ex As Exception
            MessageBox.Show("Gagal memuat grafik batang: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =======================================================
    ' FUNGSI: MEMUAT GRAFIK LINGKARAN (DETAIL PENGELUARAN)
    ' =======================================================
    Private Sub MuatGrafikPie(FilterDate As Date?)
        ChartPie.Series.Clear()
        ChartPie.Titles.Clear()
        ChartPie.Titles.Add("Grafik Pengeluaran")

        Dim seriesPie As New Series("Pengeluaran")
        seriesPie.ChartType = SeriesChartType.Doughnut ' Sesuai desain Anda

        ' Query untuk mengambil rincian pengeluaran (Keterangan)
        Dim SQLQuery As String = "SELECT Keterangan, SUM(Nominal) AS Total " &
                             "FROM pengeluaran " &
                             "WHERE MONTH(Tanggal) = @bulan AND YEAR(Tanggal) = @tahun " &
                             "GROUP BY Keterangan"

        Try
            Using conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=sikas")
                Using cmd As New MySqlCommand(SQLQuery, conn)
                    If FilterDate.HasValue Then
                        cmd.Parameters.AddWithValue("@bulan", FilterDate.Value.Month)
                        cmd.Parameters.AddWithValue("@tahun", FilterDate.Value.Year)
                    Else
                        cmd.Parameters.AddWithValue("@bulan", DateTime.Now.Month)
                        cmd.Parameters.AddWithValue("@tahun", DateTime.Now.Year)
                    End If

                    conn.Open()
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            ' Menambahkan (Nilai, Label)
                            seriesPie.Points.AddXY(dr.GetString("Keterangan"), dr.GetDouble("Total"))
                        End While
                    End Using
                End Using
            End Using

            ' Pengaturan Tampilan Grafik Pie
            seriesPie.IsValueShownAsLabel = True
            seriesPie.Label = "#PERCENT{P0}" ' Tampilkan Persentase
            seriesPie.LegendText = "#VALX" ' Tampilkan Keterangan di Legenda

            ChartPie.Series.Add(seriesPie)

        Catch ex As Exception
            MessageBox.Show("Gagal memuat grafik lingkaran: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        Dim frm As New FormDataSiswa()
        FormMaster.ActiveForm.Hide()
        frm.Show()
    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles LblJumlahPemasukan.Click

    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs) Handles Label17.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        Dim frmSiswa2 As New FormPemasukan()
        FormMaster.ActiveForm.Hide()
        frmSiswa2.Show()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        Dim frmSiswa3 As New FormPengeluaran()
        FormMaster.ActiveForm.Hide()
        frmSiswa3.Show()
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        Dim frmSiswa3 As New Formlaporan()
        FormMaster.ActiveForm.Hide()
        frmSiswa3.Show()
    End Sub

    Private Sub Panel7_Paint(sender As Object, e As PaintEventArgs) Handles Panel7.Paint

    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Dim frm11 As New FormLOGIN()
        FormMaster.ActiveForm.Hide()
        frm11.Show()
    End Sub

    Private Sub FormMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 🔴 KODE UNTUK MENAMPILKAN USERNAME LOGIN 🔴
        If Not String.IsNullOrWhiteSpace(FormLOGIN.UserNameDisplay) Then
            ' Ganti LblNamaPengguna.Text dengan nama Label yang benar
            UserNameDisplay.Text = FormLOGIN.UserNameDisplay.ToUpper()
        End If

        ' Panggil semua fungsi untuk memuat data bulan ini (Default)
        Dim tanggalHariIni As Date = DateTime.Now
        MuatDataKartu(tanggalHariIni)
        MuatGrafikBar(tanggalHariIni)
        MuatGrafikPie(tanggalHariIni)
    End Sub

    ' --- Event Handler untuk Filter (Contoh: Klik Label "Bulan") ---
    Private Sub LblFilterBulan_Click(sender As Object, e As EventArgs)
        ' (Anda bisa menambahkan logika untuk memilih bulan di sini, 
        ' atau jika Anda menambahkan DateTimePicker bernama DtPckFilterBulan)

        ' Jika menggunakan DtPckFilterBulan:
        ' Dim tanggalDipilih As Date = DtPckFilterBulan.Value

        ' Jika hanya memuat ulang bulan ini:
        Dim tanggalDipilih As Date = DateTime.Now

        MuatDataKartu(tanggalDipilih)
        MuatGrafikBar(tanggalDipilih)
        MuatGrafikPie(tanggalDipilih)

    End Sub

    Private Sub Chart2_Click(sender As Object, e As EventArgs) Handles ChartPie.Click

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        LblWaktuSaatIni.Text = DateTime.Now.ToString("hh:mm tt - dd MMMM yyyy")
    End Sub
End Class