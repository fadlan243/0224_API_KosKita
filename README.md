# KosKita API – Backend Manajemen Kos dan Penghuni

Project Akhir **Pengembangan Aplikasi Mobile 2026** – Universitas Muhammadiyah Yogyakarta

| | |
|---|---|
| Nama | Fadlan Nasrizal Parma |
| NIM | 20240140224 |
| Repository | `0224_API_KosKita` |
| Aplikasi Android | [`0224_KosKita`](https://github.com/fadlan243/0224_KosKita) |
| Tema | Bisnis |

## Deskripsi

Backend **KosKita** adalah REST API berbasis ASP.NET Core Web API yang melayani aplikasi Android KosKita. Backend menangani autentikasi JWT, manajemen kamar, data penghuni, pencatatan pembayaran sewa, keluhan, pengumuman, master data fasilitas, dan dashboard, serta penyimpanan file bukti transfer di server lokal.

Sistem memiliki dua role pengguna, yaitu Pemilik dan Penghuni. Setiap role memiliki hak akses yang berbeda sesuai kebutuhan aplikasi.

Pembayaran dilakukan secara manual di luar aplikasi. Aplikasi hanya digunakan untuk mencatat tagihan, menerima bukti transfer, dan melakukan verifikasi pembayaran oleh Pemilik.

## Teknologi

- **Framework:** ASP.NET Core Web API (.NET 8)
- **Database:** MySQL (Pomelo Entity Framework Core)
- **ORM:** Entity Framework Core
- **Autentikasi:** JWT (Access Token + Refresh Token)
- **Otorisasi:** Role-based Authorization (`Pemilik` dan `Penghuni`)
- **Dokumentasi API:** Swagger / OpenAPI
- **Hashing Password:** BCrypt
- **File Storage:** Local Storage (`wwwroot/uploads`)
- **Bahasa:** C#

## Status Fitur

Keterangan: ✅ Selesai · 🚧 Sedang dikerjakan · ⏳ Belum

| Fitur | Status | Update terakhir |
|---|---|---|
| Setup project, Swagger, dan koneksi MySQL | ✅ Selesai | 13/12/2026 |
| Autentikasi (Register, Login, Refresh, Logout) | ✅ Selesai | 13/12/2026 |
| Otorisasi berdasarkan role Pemilik dan Penghuni | ✅ Selesai | 26/12/2026 |
| CRUDS Kamar (list, tambah, ubah, hapus, detail, search) | 🚧 Penyempurnaan validasi | 26/12/2026 |
| CRUDS Penghuni (tambah, ubah, pindah, keluar, search) | ✅ Selesai | 24/12/2026 |
| CRUDS Pembayaran (generate, upload bukti, verifikasi, edit, hapus, search) | 🚧 Pengujian integrasi lanjutan | 26/12/2026 |
| Alasan penolakan bukti pembayaran dan upload ulang | ✅ Implementasi backend | 26/12/2026 |
| Batas upload bukti transfer maksimal 2 MB | ✅ Selesai | 24/12/2026 |
| Master Fasilitas (list, detail, tambah, validasi duplikat) | ✅ Implementasi backend | 26/12/2026 |
| File Storage (bukti transfer) | ✅ Selesai | 26/12/2026 |
| File Storage (foto kamar) | ⏳ Belum | - |
| CRUDS Keluhan (tanggapi, hapus, search) | ✅ Selesai | 16/12/2026 |
| CRUDS Pengumuman (search) | ✅ Selesai | 16/12/2026 |
| Dashboard Pemilik dan Penghuni | ✅ Selesai | 16/12/2026 |
| Penyesuaian backend dengan SRS dan pengujian integrasi | 🚧 Sedang dikerjakan | 26/12/2026 |

## Progress Mingguan

### Pertemuan 9 (12-18 November 2026)

**Yang dikerjakan:**
- Memilih tema (Bisnis) dan judul project KosKita.
- Menyusun deskripsi singkat project.
- Merancang fitur awal, role pengguna, dan struktur database.

**Rencana berikutnya:** Menyusun SRS sesuai template.

---

### Pertemuan 10 (19-25 November 2026)

**Yang dikerjakan:**
- Menyusun SRS KosKita sesuai template.
- Membuat repository untuk backend.

**Rencana berikutnya:** Melengkapi SRS KosKita dan mulai setup database.

---

### Pertemuan 11 (26 November - 2 Desember 2026)

**Yang dikerjakan:**
- Finalisasi database `koskita.sql`.
- Setup project ASP.NET Core Web API (.NET 8).
- Install paket Pomelo MySQL, JWT Bearer, BCrypt, dan Swashbuckle.

**Rencana berikutnya:** Implementasi autentikasi JWT.

---

### Pertemuan 12 (3-9 Desember 2026)

**Yang dikerjakan:**
- Implementasi Model, DbContext, dan seeder Owner.
- Implementasi `AuthController` (Register, Login, Refresh, Logout).
- Pengujian autentikasi melalui Swagger.
- Pengujian login Pemilik.

**Rencana berikutnya:** Push ke GitHub dan mulai CRUDS Kamar.

---

### Pertemuan 13 (10-16 Desember 2026)

**Yang dikerjakan:**
- Push backend ke GitHub (`0224_API_KosKita`).
- Implementasi CRUDS Kamar (GET, POST, PUT, DELETE).
- Implementasi CRUDS Penghuni (GET, POST, PUT, PATCH pindah, PATCH keluar, DELETE).
- Implementasi CRUDS Pembayaran (generate, upload bukti, verify, edit, search).
- Implementasi CRUDS Keluhan (GET, POST, PUT, PATCH tanggapi, DELETE, search).
- Implementasi CRUDS Pengumuman (GET, POST, PUT, DELETE, search).
- Implementasi Dashboard Pemilik dan Penghuni.
- Pengujian endpoint melalui Swagger.

**Rencana berikutnya:** Integrasi dengan aplikasi Android, bug fixing, dan dokumentasi.

---

### Pertemuan 14 (17-23 Desember 2026)

**Yang dikerjakan:**
- Pengujian integrasi endpoint dengan aplikasi Android di emulator.
- Menyempurnakan validasi tambah penghuni: akun belum menempati kamar aktif, kamar harus berstatus Kosong, nomor HP hanya angka, dan tanggal masuk tidak boleh di masa depan.
- Menambahkan endpoint `GET /api/users` untuk kebutuhan pemilihan akun pada form tambah penghuni.
- Menambahkan filter role dan akun yang belum menempati kamar.
- Menelusuri dan memperbaiki bug tambah penghuni terkait constraint `UserId` unik pada tabel Penghuni.
- Memperbaiki alur penempatan kembali penghuni lama.
- Menyesuaikan validasi ukuran bukti transfer maksimal 2 MB.
- Memeriksa kesesuaian backend dengan SRS.

**Rencana berikutnya:** Menyempurnakan pembayaran, fasilitas kamar, dan pengujian integrasi.

---

### Pertemuan 15 (24-30 Desember 2026)

**Yang dikerjakan:**
- Memperbarui validasi dan pengelolaan data pada `AuthController` dan `KamarController`.
- Menyempurnakan `PembayaranController` untuk mendukung alasan penolakan bukti pembayaran.
- Menambahkan properti `AlasanPenolakan` pada model Pembayaran dan konfigurasi database.
- Menambahkan validasi alasan penolakan dengan batas maksimal 500 karakter.
- Mengatur agar pembayaran yang ditolak kembali ke status Belum sehingga Penghuni dapat mengunggah ulang bukti transfer.
- Menambahkan endpoint penghapusan tagihan dengan ketentuan hanya tagihan berstatus Belum yang dapat dihapus.
- Menambahkan master data Fasilitas menggunakan tabel `Fasilitas` pada MySQL.
- Membuat `FasilitasController`, `FasilitasDtos`, dan model `Fasilitas`.
- Menambahkan endpoint untuk melihat daftar fasilitas, melihat detail fasilitas, dan menambahkan fasilitas baru.
- Menambahkan validasi nama fasilitas, normalisasi huruf besar-kecil, dan pencegahan data duplikat.
- Menguji endpoint fasilitas melalui Swagger, termasuk respons berhasil dan validasi kesalahan.
- Melakukan commit perubahan backend secara terpisah untuk setiap file.

**Rencana berikutnya:**
- Melanjutkan pengujian seluruh endpoint bersama aplikasi Android.
- Menyelesaikan integrasi file storage foto kamar.
- Menguji seluruh aturan validasi dan otorisasi berdasarkan SRS.
- Menyempurnakan pengelolaan pembayaran dan penghuni.
- Melakukan pengujian performa dan keamanan API.
- Memperbarui dokumentasi endpoint sesuai implementasi akhir.

## Struktur Folder

```text
0224_API_KosKita/
├── Controllers/
│   ├── AuthController.cs
│   ├── UsersController.cs
│   ├── KamarController.cs
│   ├── PenghuniController.cs
│   ├── PembayaranController.cs
│   ├── FasilitasController.cs
│   ├── KeluhanController.cs
│   ├── PengumumanController.cs
│   └── DashboardController.cs
├── Data/
│   ├── AppDbContext.cs
│   └── DbSeeder.cs
├── Dtos/
│   ├── AuthDtos.cs
│   ├── KamarDtos.cs
│   ├── PenghuniDtos.cs
│   ├── PembayaranDtos.cs
│   ├── FasilitasDtos.cs
│   ├── KeluhanDtos.cs
│   └── PengumumanDtos.cs
├── Models/
│   ├── User.cs
│   ├── RefreshToken.cs
│   ├── Kamar.cs
│   ├── Penghuni.cs
│   ├── Pembayaran.cs
│   ├── Fasilitas.cs
│   ├── Keluhan.cs
│   └── Pengumuman.cs
├── Services/
│   ├── JwtService.cs
│   └── PasswordHasher.cs
├── wwwroot/
│   └── uploads/
│       └── pembayaran/
├── database/
│   └── koskita.sql
├── appsettings.json
├── Program.cs
└── README.md
```

## Cara Menjalankan

1. Clone repository:

   ```bash
   git clone https://github.com/fadlan243/0224_API_KosKita.git
   ```

2. Buka folder project backend.

3. Import database `database/koskita.sql` ke MySQL melalui XAMPP atau phpMyAdmin.

4. Pastikan database sudah memiliki tabel yang diperlukan, termasuk tabel `Fasilitas` dan kolom `AlasanPenolakan` pada tabel `Pembayaran`. Jika belum, jalankan skrip SQL penyesuaian database yang sesuai dengan implementasi backend.

5. Sesuaikan connection string pada `appsettings.json`.

6. Jalankan backend:

   ```bash
   dotnet restore
   dotnet run
   ```

7. Buka Swagger melalui alamat yang ditampilkan pada terminal:

   ```text
   http://localhost:<port>/swagger
   ```

8. Login menggunakan akun Pemilik default:

   - Email: `owner@koskita.local`
   - Password: `Owner123!`

Untuk aplikasi Android pada emulator, backend dapat diakses melalui:

```text
http://10.0.2.2:<port>/
```

Untuk perangkat Android fisik, gunakan alamat IP LAN komputer yang menjalankan backend.

## Aturan Bisnis Utama

### Autentikasi dan Pengguna

- Akun **Pemilik** dibuat melalui seeder.
- Akun **Penghuni** dibuat melalui halaman registrasi.
- Registrasi mandiri hanya diperbolehkan untuk role Penghuni.
- Pengguna harus melakukan autentikasi sebelum mengakses endpoint yang dilindungi.
- Hak akses dibedakan berdasarkan role Pemilik dan Penghuni.

### Kamar dan Penghuni

- Penghuni hanya dapat ditempatkan pada kamar berstatus **Kosong**.
- Satu akun hanya boleh memiliki satu penempatan kamar aktif.
- Nomor HP hanya boleh berisi angka.
- Tanggal masuk tidak boleh berada di masa depan.
- Status kamar berubah otomatis menjadi **Terisi** ketika penghuni ditempatkan dan menjadi **Kosong** ketika penghuni keluar atau pindah.
- Kamar yang masih memiliki penghuni aktif tidak dapat dinonaktifkan.
- Kamar yang memiliki riwayat penghuni tidak dapat dihapus.

### Fasilitas

- Daftar fasilitas disimpan pada tabel master `Fasilitas`.
- Pemilik dapat melihat daftar fasilitas dan menambahkan fasilitas baru.
- Nama fasilitas wajib diisi dan maksimal 50 karakter.
- Nama fasilitas dinormalisasi untuk mencegah duplikasi berdasarkan perbedaan huruf besar dan kecil.
- Penghuni hanya dapat melihat data fasilitas melalui fitur yang diizinkan.

### Pembayaran

- Tagihan dibuat oleh Pemilik untuk penghuni aktif.
- Tagihan hanya dapat diedit ketika berstatus **Belum**.
- Tagihan hanya dapat dihapus ketika berstatus **Belum**.
- Bukti transfer hanya menerima format JPG, JPEG, dan PNG.
- Ukuran maksimal file bukti transfer adalah 2 MB.
- Pembayaran yang disetujui berubah menjadi **Lunas**.
- Pembayaran yang ditolak wajib memiliki alasan penolakan.
- Pembayaran yang ditolak kembali ke status **Belum** agar Penghuni dapat mengunggah ulang bukti transfer.
- Alasan penolakan disimpan pada data pembayaran agar dapat ditampilkan kepada Penghuni.

### Keluhan dan Pengumuman

- Penghuni hanya dapat mengakses dan mengelola keluhan miliknya sendiri sesuai aturan status.
- Pemilik dapat melihat dan menanggapi keluhan penghuni.
- Pengumuman hanya dapat dibuat, diubah, dan dihapus oleh Pemilik.

## Endpoint

Seluruh endpoint di bawah ini memerlukan autentikasi kecuali endpoint yang diberi keterangan publik.

### Autentikasi

| Method | Endpoint | Keterangan |
|---|---|---|
| POST | `/api/auth/register` | Registrasi akun Penghuni (publik) |
| POST | `/api/auth/login` | Login (publik) |
| POST | `/api/auth/refresh` | Memperbarui Access Token menggunakan Refresh Token |
| POST | `/api/auth/logout` | Logout dan mencabut Refresh Token |

### Pengguna

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/users` | Daftar akun, mendukung `?role=` dan `?belumMenempati=` (Pemilik) |

### Kamar

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/kamar` | Daftar kamar, mendukung `?search=` dan `?status=` |
| GET | `/api/kamar/{id}` | Detail kamar |
| POST | `/api/kamar` | Tambah kamar (Pemilik) |
| PUT | `/api/kamar/{id}` | Ubah kamar (Pemilik) |
| DELETE | `/api/kamar/{id}` | Hapus kamar (Pemilik) |

### Fasilitas

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/fasilitas` | Daftar seluruh fasilitas |
| GET | `/api/fasilitas/{id}` | Detail fasilitas |
| POST | `/api/fasilitas` | Tambah fasilitas baru (Pemilik) |

### Penghuni

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/penghuni` | Daftar penghuni, mendukung `?search=` |
| POST | `/api/penghuni` | Tempatkan akun Penghuni ke kamar (Pemilik) |
| PUT | `/api/penghuni/{id}` | Ubah data penghuni (Pemilik) |
| PATCH | `/api/penghuni/{id}/pindah` | Pindah kamar (Pemilik) |
| PATCH | `/api/penghuni/{id}/keluar` | Tandai penghuni keluar (Pemilik) |
| DELETE | `/api/penghuni/{id}` | Hapus atau keluarkan penghuni sesuai implementasi endpoint (Pemilik) |

### Pembayaran

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/pembayaran` | Daftar tagihan, mendukung `?bulan=` dan `?tahun=` |
| GET | `/api/pembayaran/search` | Pencarian berdasarkan `?nama=`, `?bulan=`, `?tahun=`, dan `?status=` |
| POST | `/api/pembayaran/generate` | Membuat tagihan bulanan untuk penghuni aktif (Pemilik) |
| PUT | `/api/pembayaran/{id}` | Mengubah tagihan, hanya status Belum (Pemilik) |
| DELETE | `/api/pembayaran/{id}` | Menghapus tagihan, hanya status Belum (Pemilik) |
| POST | `/api/pembayaran/{id}/bukti` | Mengunggah bukti transfer (Penghuni) |
| PATCH | `/api/pembayaran/{id}/verify` | Menyetujui atau menolak pembayaran (Pemilik) |

### Keluhan

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/keluhan` | Daftar keluhan, mendukung `?search=` dan `?status=` |
| POST | `/api/keluhan` | Mengirim keluhan (Penghuni) |
| PUT | `/api/keluhan/{id}` | Mengubah keluhan, hanya status Baru (Penghuni) |
| PATCH | `/api/keluhan/{id}/tanggapi` | Menanggapi keluhan (Pemilik) |
| DELETE | `/api/keluhan/{id}` | Menghapus keluhan sesuai hak akses |

### Pengumuman

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/pengumuman` | Daftar pengumuman, mendukung `?search=` |
| POST | `/api/pengumuman` | Membuat pengumuman (Pemilik) |
| PUT | `/api/pengumuman/{id}` | Mengubah pengumuman (Pemilik) |
| DELETE | `/api/pengumuman/{id}` | Menghapus pengumuman (Pemilik) |

### Dashboard

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/dashboard/owner` | Ringkasan dashboard Pemilik |
| GET | `/api/dashboard/penghuni` | Ringkasan beranda Penghuni |

## Dokumen

SRS, diagram Activity, Flow, Use Case, dan ERD tersedia pada folder `docs/` di repository Mobile [`0224_KosKita`](https://github.com/fadlan243/0224_KosKita).
