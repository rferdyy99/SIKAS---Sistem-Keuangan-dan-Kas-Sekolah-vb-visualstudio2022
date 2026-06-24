# SIKAS - Sistem Keuangan dan Kas Sekolah 💼📐

SIKAS (Sistem Keuangan dan Kas Sekolah) adalah aplikasi desktop berbasis **Windows Forms (VB.NET)** yang diintegrasikan dengan basis data **MySQL**. Aplikasi ini dirancang khusus untuk mendigitalisasi, mengelola, dan memvisualisasikan arus kas masuk (*cash inflow*) serta arus kas keluar (*cash outflow*) instansi pendidikan secara *real-time*, transparan, dan akuntabel.

Aplikasi ini mengimplementasikan **Role-Based Access Control (RBAC)** untuk membatasi hak akses fungsionalitas sistem demi menjaga integritas data keuangan dari perubahan yang tidak sah.

---

## 🚀 Fitur Utama

*   **Autentikasi & Manajemen Sesi Cerdas**
    *   Sistem login terpusat dengan verifikasi kredensial aman terhadap basis data.
    *   Pengambilan peran pengguna (*role retrieval*) otomatis untuk menentukan hak akses modul.
*   **Visualisasi Dashboard Manajerial (Eksekutif)**
    *   Kartu Indikator Kinerja Utama (KPI) untuk *Total Pemasukan*, *Total Pengeluaran*, dan *Saldo Kas Terkini* secara otomatis.
    *   Grafik Batang (*Column Chart*) interaktif untuk memantau tren fluktuasi pemasukan harian.
    *   Grafik Donat (*Doughnut Chart*) untuk menganalisis proporsi alokasi dana pengeluaran.
    *   Label waktu/jam digital *real-time* yang terintegrasi menggunakan komponen *System.Windows.Forms.Timer*.
*   **Manajemen Data Induk Siswa (Master Data)**
    *   Operasi CRUD (*Create, Read, Update, Delete*) terpusat untuk data siswa.
    *   Fitur pencarian cepat berbasis Nomor Induk Siswa (NIS) dan Nama.
    *   Indikator status administrasi dinamis ("Belum Terbayar" / "Proses Pelunasan") langsung dari tabel induk.
*   **Pengelolaan Transaksi Pemasukan (Inflow)**
    *   Pencatatan dana internal siswa (SPP, Buku, Ekstrakurikuler) maupun dana luar (BOS, Bantuan, Donasi).
    *   Kalkulasi total agregasi nominal otomatis pada *footer* tabel transaksi.
*   **Pengelolaan Transaksi Pengeluaran (Outflow)**
    *   Pencatatan belanja operasional sekolah (Pengadaan sarana prasarana, mebel, dll.).
    *   Fitur filtrasi riwayat belanja berbasis rentang waktu (*Date-Picker*).
*   **Konsolidasi Laporan & Ekspor PDF**
    *   Tampilan komparatif berdampingan (*side-by-side view*) antara pemasukan dan pengeluaran per periode bulanan.
    *   Fitur *Document Generation* untuk mencetak atau mengekspor rekapitulasi laporan keuangan langsung ke format PDF.

---

## 🔒 Hak Akses Pengguna (Role-Based Access Control)

Sistem membagi otoritas fitur ke dalam tingkatan level pengguna yang ketat untuk menghindari penyalahgunaan data:

| Fitur / Modul | Admin / Bendahara | Kepala Sekolah |
| :--- | :---: | :---: |
| **Lihat Dashboard & Grafik** | ✅ Aktif | ✅ Aktif |
| **Lihat Data Siswa & Transaksi** | ✅ Aktif | ✅ Aktif |
| **Tambah / Edit Data Siswa** | ✅ Aktif | ❌ Dinonaktifkan |
| **Tambah / Edit Transaksi Kas** | ✅ Aktif | ❌ Dinonaktifkan (Read-Only) |
| **Hapus Riwayat Transaksi** | ✅ Aktif | ❌ Dinonaktifkan |
| **Ekspor Laporan PDF** | ✅ Aktif | ✅ Aktif |

---

## 🛠️ Spesifikasi Teknologi

*   **Bahasa Pemrograman:** Visual Basic .NET (VB.NET)
*   **Framework:** .NET Framework (Windows Forms)
*   **Basis Data:** MySQL v8.0 / MariaDB
*   **Library Dependensi:**
    *   `MySql.Data.MySqlClient` (Konektor Basis Data)
    *   `System.Windows.Forms.DataVisualization.Charting` (Engine Visualisasi Grafik)
    *   `BouncyCastle` / Library Ekspor PDF terkait (Generasi Dokumen Laporan)
*   **IDE Pendukung:** Visual Studio

---

## 🗄️ Struktur Basis Data (Skema Utama)

Aplikasi SIKAS menggunakan basis data bernama `sikas` dengan beberapa tabel inti sebagai berikut:

1.  **`login`**: Menyimpan kredensial pengguna (`id`, `username`, `password`, `level`).
2.  **`data_siswa`**: Menyimpan berkas induk data murid (`NIS`, `Nama_siswa`, `Kelas`).
3.  **`pemasukan`**: Mencatat histori transaksi kas masuk (`id`, `NIS`, `Tanggal_masuk`, `Pembayaran`, `Jumlah`).
4.  **`pengeluaran`**: Mencatat histori pengeluaran kas (`ID`, `Tanggal`, `Keterangan`, `Nominal`).
5.  **`Tabel_Tagihan`**: Menyimpan master data jenis dan komponen nominal tarif sekolah.

---

## 💻 Cara Instalasi & Menjalankan Proyek

### Prerequisites
*   Pastikan Anda sudah menginstal aplikasi **XAMPP** (atau MySQL Server mandiri).
*   Gunakan **Visual Studio** dengan beban kerja (*workload*) *.NET Desktop Development* terinstal.

### Langkah-langkah
1.  **Clone atau Unduh Repositori**
```bash
    git clone [https://github.com/username/sikas.git](https://github.com/username/sikas.git)
    ```
2.  **Impor Basis Data**
    *   Buka browser dan akses `http://localhost/phpmyadmin/`.
    *   Buat database baru bernama `sikas`.
    *   Impor berkas struktur SQL database yang tersedia di dalam folder proyek.
3.  **Konfigurasi Koneksi**
    *   Buka solusi proyek (`.sln`) menggunakan Visual Studio.
    *   Pastikan string koneksi pada *source-code* sudah sesuai dengan pengaturan server lokal Anda:
```vb
        "server=localhost;port=3306;username=root;password=;database=sikas"
        ```
4.  **Build & Run**
    *   Tekan tombol `Start` atau kombinasi `F5` pada Visual Studio untuk melakukan kompilasi dan menjalankan sistem.

---

## 👥 Kontributor Proyek

*   **Muhammad Hestiavin Daffa** - *Lead Developer & UI/UX Designer*
*   **Rahmat Ferdiyansyah** - *Software Engineer Collaborator*
*   **Ahmad Alwi Tio Wicaksono** - *Academic Project Teammate*
