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

Backend **KosKita** adalah REST API berbasis ASP.NET Core Web API yang melayani aplikasi Android KosKita. Backend menangani autentikasi JWT, manajemen kamar, data penghuni, pencatatan pembayaran sewa, keluhan, pengumuman, dan dashboard, serta penyimpanan file bukti transfer di server lokal.

## Teknologi

- **Framework:** ASP.NET Core Web API (.NET 8)
- **Database:** MySQL (Pomelo EF Core)
- **Autentikasi:** JWT (Access Token + Refresh Token)
- **Otorisasi:** Role-based (`Pemilik` dan `Penghuni`)
- **Dokumentasi API:** Swagger / OpenAPI
- **Hashing Password:** BCrypt
- **File Storage:** Local (`wwwroot/uploads`)

## Status Fitur

Keterangan: ✅ Selesai · 🚧 Sedang dikerjakan · ⏳ Belum

| Fitur | Status | Update terakhir |
|---|---|---|
| Setup project + Swagger + koneksi MySQL | ✅ Selesai | 13/12/2026 |
| Autentikasi (Register, Login, Refresh, Logout) | ✅ Selesai | 13/12/2026 |
| CRUDS Kamar | ✅ Selesai | 15/12/2026 |
| CRUDS Penghuni (status kamar otomatis, update, pindah, keluar) | ✅ Selesai | 15/12/2026 |
| CRUDS Pembayaran (generate, upload bukti, verifikasi, edit, search) | ✅ Selesai | 15/12/2026 |
| File Storage (bukti transfer) | ✅ Selesai | 13/12/2026 |
| File Storage (foto kamar) | ⏳ Belum | - |
| CRUDS Keluhan (tanggapi, hapus, search) | ✅ Selesai | 16/12/2026 |
| CRUDS Pengumuman (search) | ✅ Selesai | 16/12/2026 |
| Dashboard (Pemilik dan Penghuni) | ✅ Selesai | 16/12/2026 |
| Penyesuaian dengan SRS (tagihan manual, hapus tagihan, foto kamar, aturan hapus penghuni, batas file) | 🚧 Sedang dikerjakan | 22/12/2026 |

## Progress Mingguan

### Pertemuan 9 (12-18 November 2026)
**Yang dikerjakan:**
- Memilih tema (Bisnis) dan judul project KosKita
- Menyusun deskripsi singkat project
- Merancang fitur awal, role pengguna, dan struktur database

**Rencana berikutnya:** Menyusun SRS sesuai template

---

### Pertemuan 10 (19-25 November 2026)
**Yang dikerjakan:**
- Menyusun SRS KosKita sesuai template
- Membuat repository untuk backend

**Rencana berikutnya:** Melengkapi SRS KosKita dan mulai setup database

---

### Pertemuan 11 (26 November - 2 Desember 2026)
**Yang dikerjakan:**
- Finalisasi database `koskita.sql` (7 tabel)
- Setup project ASP.NET Core Web API (.NET 8)
- Install paket: Pomelo MySQL, JWT Bearer, BCrypt, Swashbuckle

**Rencana berikutnya:** Implementasi autentikasi JWT

---

### Pertemuan 12 (3-9 Desember 2026)
**Yang dikerjakan:**
- Implementasi model, DbContext, dan seeder Owner
- Implementasi `AuthController` (Register, Login, Refresh, Logout)
- Uji autentikasi di Swagger, login Pemilik berhasil

**Rencana berikutnya:** Push ke GitHub dan mulai CRUDS Kamar

---

### Pertemuan 13 (10-16 Desember 2026)
**Yang dikerjakan:**
- Push backend ke GitHub (`0224_API_KosKita`)
- Implementasi CRUDS Kamar (GET, POST, PUT, DELETE)
- Implementasi CRUDS Penghuni (GET, POST, PUT, PATCH pindah, PATCH keluar, DELETE)
- Implementasi CRUDS Pembayaran (generate, upload bukti, verify, edit, search)
- Implementasi CRUDS Keluhan (GET, POST, PUT, PATCH tanggapi, DELETE, search)
- Implementasi CRUDS Pengumuman (GET, POST, PUT, DELETE, search)
- Implementasi Dashboard (Pemilik, Penghuni)
- Pengujian endpoint di Swagger

**Rencana berikutnya:** Integrasi dengan aplikasi Android, bug fixing, dan dokumentasi

---

### Pertemuan 14 (17-23 Desember 2026)
**Yang dikerjakan:**
- Pengujian integrasi semua endpoint dengan aplikasi Android di emulator
- Menyempurnakan validasi tambah penghuni: akun belum menempati kamar aktif, kamar harus berstatus Kosong, No HP hanya angka, dan tanggal masuk tidak boleh di masa depan
- Menambahkan endpoint `GET /api/users` (filter role dan akun yang belum menempati kamar) untuk form tambah penghuni di Android
- Menelusuri bug tambah penghuni (error 500) yang berkaitan dengan constraint `UserId` unik di tabel Penghuni
- Memeriksa kesesuaian backend dengan SRS dan menyusun daftar kekurangan

**Rencana berikutnya:** Menyesuaikan backend dengan SRS: pembuatan dan penghapusan tagihan manual, upload foto kamar, batas ukuran file 2 MB, dan aturan hapus penghuni

## Struktur Folder

```text
0224_API_KosKita/
├── Controllers/        (AuthController, UsersController, KamarController,
│                        PenghuniController, PembayaranController,
│                        KeluhanController, PengumumanController, DashboardController)
├── Data/               (AppDbContext, DbSeeder)
├── Dtos/               (AuthDtos, KamarDtos, PenghuniDtos, PembayaranDtos,
│                        KeluhanDtos, PengumumanDtos)
├── Models/             (User, RefreshToken, Kamar, Penghuni, Pembayaran,
│                        Keluhan, Pengumuman)
├── Services/           (JwtService, PasswordHasher)
├── wwwroot/uploads/    (file upload: bukti transfer)
├── database/           (koskita.sql)
├── appsettings.json
├── Program.cs
└── README.md
```

## Cara Menjalankan

1. Clone repo:
   ```bash
   git clone https://github.com/fadlan243/0224_API_KosKita.git
   ```
2. Import `database/koskita.sql` ke MySQL (XAMPP / phpMyAdmin).
3. Sesuaikan connection string di `appsettings.json` jika perlu.
4. Jalankan:
   ```bash
   dotnet run
   ```
5. Buka Swagger di `http://localhost:<port>/swagger` (lihat port di terminal).
6. Login sebagai Pemilik default:
   - Email: `owner@koskita.local`
   - Password: `Owner123!`

Untuk aplikasi Android di emulator, backend diakses lewat `http://10.0.2.2:<port>/`.

## Aturan Bisnis Utama

- Akun **Pemilik** dibuat lewat seeder. Akun **Penghuni** dibuat lewat registrasi, lalu ditempatkan ke kamar oleh Pemilik.
- Penghuni hanya bisa ditempatkan di kamar berstatus **Kosong**, dan satu akun hanya boleh menempati satu kamar aktif.
- Tanggal masuk penghuni tidak boleh di masa depan, dan No HP hanya berisi angka.
- Status kamar berubah otomatis: **Terisi** saat penghuni masuk atau pindah ke kamar itu, dan **Kosong** saat penghuni keluar atau pindah.
- Kamar yang masih memiliki penghuni aktif tidak bisa dinonaktifkan, dan kamar yang pernah memiliki penghuni tidak bisa dihapus.
- Tagihan hanya bisa diedit selama berstatus **Belum**. Bukti transfer yang ditolak mengembalikan tagihan ke status **Belum**.
- Upload bukti transfer hanya menerima file **JPG/JPEG/PNG**.
- Penghuni hanya dapat melihat data miliknya sendiri (tagihan dan keluhan).
- Upload bukti transfer hanya menerima file **JPG/JPEG/PNG** dengan ukuran maksimal **2 MB**.

## Endpoint

### Autentikasi (publik)
| Method | Endpoint | Keterangan |
|---|---|---|
| POST | `/api/auth/register` | Registrasi akun Penghuni |
| POST | `/api/auth/login` | Login |
| POST | `/api/auth/refresh` | Perbarui Access Token memakai Refresh Token |
| POST | `/api/auth/logout` | Logout dan cabut Refresh Token (butuh token) |

### Pengguna (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/users` | Daftar akun, mendukung `?role=` dan `?belumMenempati=` (Pemilik) |

### Kamar (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/kamar` | Daftar kamar (semua role), mendukung `?search=` dan `?status=` |
| GET | `/api/kamar/{id}` | Detail kamar |
| POST | `/api/kamar` | Tambah kamar (Pemilik) |
| PUT | `/api/kamar/{id}` | Ubah kamar (Pemilik) |
| DELETE | `/api/kamar/{id}` | Hapus kamar (Pemilik) |

### Penghuni (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/penghuni` | Daftar penghuni, mendukung `?search=` |
| POST | `/api/penghuni` | Tempatkan akun Penghuni ke kamar (Pemilik) |
| PUT | `/api/penghuni/{id}` | Ubah data penghuni (Pemilik) |
| PATCH | `/api/penghuni/{id}/pindah` | Pindah kamar (Pemilik) |
| PATCH | `/api/penghuni/{id}/keluar` | Tandai keluar (Pemilik) |
| DELETE | `/api/penghuni/{id}` | Keluarkan penghuni dan kosongkan kamar (Pemilik) |

### Pembayaran (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/pembayaran` | Daftar tagihan, mendukung `?bulan=&tahun=` |
| GET | `/api/pembayaran/search` | Pencarian: `?nama=&bulan=&tahun=&status=` |
| POST | `/api/pembayaran/generate` | Buat tagihan bulanan untuk semua penghuni aktif (Pemilik) |
| PUT | `/api/pembayaran/{id}` | Ubah tagihan, hanya status Belum (Pemilik) |
| POST | `/api/pembayaran/{id}/bukti` | Unggah bukti transfer (Penghuni) |
| PATCH | `/api/pembayaran/{id}/verify` | Setujui atau tolak pembayaran (Pemilik) |

### Keluhan (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/keluhan` | Daftar keluhan, mendukung `?search=` dan `?status=` |
| POST | `/api/keluhan` | Kirim keluhan (Penghuni) |
| PUT | `/api/keluhan/{id}` | Ubah keluhan, hanya saat status Baru (Penghuni) |
| PATCH | `/api/keluhan/{id}/tanggapi` | Tanggapi keluhan (Pemilik) |
| DELETE | `/api/keluhan/{id}` | Hapus keluhan (Penghuni miliknya, Pemilik semua) |

### Pengumuman (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/pengumuman` | Daftar pengumuman, mendukung `?search=` |
| POST | `/api/pengumuman` | Buat pengumuman (Pemilik) |
| PUT | `/api/pengumuman/{id}` | Ubah pengumuman (Pemilik) |
| DELETE | `/api/pengumuman/{id}` | Hapus pengumuman (Pemilik) |

### Dashboard (butuh token)
| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/dashboard/owner` | Ringkasan untuk Pemilik |
| GET | `/api/dashboard/penghuni` | Beranda untuk Penghuni |

## Dokumen

- SRS, diagram, dan ERD ada di folder `docs/` pada repository Mobile (`0224_KosKita`).
