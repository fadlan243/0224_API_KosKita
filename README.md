# KosKita API – Backend Manajemen Kos dan Penghuni

Project Akhir **Pengembangan Aplikasi Mobile 2026** – Universitas Muhammadiyah Yogyakarta

| | |
|---|---|
| Nama | Fadlan Nasrizal Parma |
| NIM | 20240140224 |
| Repository | `0224_API_KosKita` |
| Tema | Bisnis |

## Deskripsi

Backend **KosKita** adalah REST API berbasis ASP.NET Core Web API yang melayani aplikasi Android KosKita. Backend menangani autentikasi JWT, manajemen kamar, data penghuni, pencatatan pembayaran sewa, keluhan, pengumuman, dan dashboard, serta penyimpanan file (foto kamar & bukti transfer) di server lokal.

## Teknologi

- **Framework:** ASP.NET Core Web API (.NET 8)
- **Database:** MySQL (Pomelo EF Core)
- **Autentikasi:** JWT (Access Token + Refresh Token)
- **Dokumentasi API:** Swagger / OpenAPI
- **Hashing Password:** BCrypt
- **File Storage:** Local (wwwroot/uploads)

## Status Fitur

Keterangan: ✅ Selesai · 🚧 Sedang dikerjakan · ⏳ Belum

| Fitur | Status | Update terakhir |
|---|---|---|
| Setup project + Swagger + koneksi MySQL | ✅ Selesai | 13/12/2026 |
| Autentikasi (Register, Login, Refresh, Logout) | ✅ Selesai | 13/12/2026 |
| CRUDS Kamar | ✅ Selesai | 15/12/2026 |
| CRUDS Penghuni (dengan logika otomatis status kamar + update + pindah + keluar) | ✅ Selesai | 15/12/2026 |
| CRUDS Pembayaran (Generate, Upload Bukti, Verify, Edit, Search) | ✅ Selesai | 15/12/2026 |
| File Storage (foto kamar dan bukti transfer) | ✅ Selesai | 13/12/2026 |
| CRUDS Keluhan (dengan tanggapi + delete + search) | ✅ Selesai | 16/12/2026 |
| CRUDS Pengumuman (dengan search) | ✅ Selesai | 16/12/2026 |
| Dashboard (owner + tenant) | ✅ Selesai | 16/12/2026 |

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
- Uji autentikasi di Swagger → Login owner sukses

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
- Implementasi Dashboard (owner, penghuni)
- Semua endpoint sudah diuji di Swagger

**Rencana berikutnya:** Finalisasi backend — bug fixing, dokumentasi

---

### Pertemuan 14 (17-23 Desember 2026)
**Yang dikerjakan:**
- Finalisasi backend — semua endpoint sudah lengkap dan teruji
- Bug fixing dan penyempurnaan validasi

**Rencana berikutnya:** Siap untuk sidang

## Struktur Folder

```text
0224_API_KosKita/
├── Controllers/        (AuthController, KamarController, PenghuniController,
│                        PembayaranController, KeluhanController, PengumumanController,
│                        DashboardController)
├── Data/               (AppDbContext, DbSeeder)
├── Dtos/               (AuthDtos, KamarDtos, PenghuniDtos, PembayaranDtos,
│                        KeluhanDtos, PengumumanDtos)
├── Models/             (User, RefreshToken, Kamar, Penghuni, Pembayaran,
│                        Keluhan, Pengumuman)
├── Services/           (JwtService, PasswordHasher)
├── wwwroot/uploads/    (file upload: foto kamar, bukti transfer)
├── database/           (koskita.sql)
├── appsettings.json
├── Program.cs
└── README.md
```

Cara Menjalankan
Clone repo: git clone https://github.com/fadlan243/0224_API_KosKita.git

Import database/koskita.sql ke MySQL (XAMPP/phpMyAdmin)

Sesuaikan connection string di appsettings.json jika perlu

Jalankan: dotnet run

Buka Swagger di http://localhost:<port>/swagger (lihat port di terminal)

Login sebagai Pemilik default:

Email: owner@koskita.local

Password: Owner123!

Endpoint
Autentikasi (publik)
POST /api/auth/register — Registrasi Pemilik

POST /api/auth/login — Login

POST /api/auth/refresh — Refresh Access Token

POST /api/auth/logout — Logout (butuh token)

Kamar (butuh token)
GET /api/kamar — List kamar (semua role) — mendukung ?search= dan ?status=

GET /api/kamar/{id} — Detail kamar

POST /api/kamar — Tambah kamar (Pemilik)

PUT /api/kamar/{id} — Update kamar (Pemilik)

DELETE /api/kamar/{id} — Hapus kamar (Pemilik)

Penghuni (butuh token)
GET /api/penghuni — List penghuni — mendukung ?search=

POST /api/penghuni — Tambah penghuni + akun login (Pemilik)

PUT /api/penghuni/{id} — Update penghuni (Pemilik)

PATCH /api/penghuni/{id}/pindah — Pindah kamar (Pemilik)

PATCH /api/penghuni/{id}/keluar — Tandai keluar (Pemilik)

DELETE /api/penghuni/{id} — Keluarkan penghuni & kosongkan kamar (Pemilik)

Pembayaran (butuh token)
GET /api/pembayaran — List tagihan — mendukung ?bulan=&tahun=

GET /api/pembayaran/search — Search — mendukung ?nama=&bulan=&tahun=&status=

POST /api/pembayaran/generate — Generate tagihan bulanan (Pemilik)

PUT /api/pembayaran/{id} — Edit tagihan (Pemilik, hanya status Belum)

POST /api/pembayaran/{id}/bukti — Upload bukti transfer (Penghuni)

PATCH /api/pembayaran/{id}/verify — Verifikasi/tolak pembayaran (Pemilik)

Keluhan (butuh token)
GET /api/keluhan — List keluhan — mendukung ?search=&status=

POST /api/keluhan — Kirim keluhan (Penghuni)

PUT /api/keluhan/{id} — Edit keluhan (Penghuni, hanya saat status Baru)

PATCH /api/keluhan/{id}/tanggapi — Tanggapi keluhan (Pemilik)

DELETE /api/keluhan/{id} — Hapus keluhan (Penghuni miliknya, Pemilik semua)

Pengumuman (butuh token)
GET /api/pengumuman — List pengumuman — mendukung ?search=

POST /api/pengumuman — Buat pengumuman (Pemilik)

PUT /api/pengumuman/{id} — Edit pengumuman (Pemilik)

DELETE /api/pengumuman/{id} — Hapus pengumuman (Pemilik)

Dashboard (butuh token)
GET /api/dashboard/owner — Dashboard Pemilik (Pemilik)

GET /api/dashboard/penghuni — Beranda Penghuni (Penghuni)

Dokumen
SRS: docs/ (di repository Mobile)

text

---

## 📌 Setelah Update README API

Silakan commit:

```cmd
git add README.md
git commit -m "docs: update README lengkap — status fitur dan endpoint terbaru"
git push
```
