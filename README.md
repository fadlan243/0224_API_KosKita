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
| CRUDS Kamar | ✅ Selesai | 13/12/2026 |
| CRUDS Penghuni (dengan logika otomatis status kamar) | ✅ Selesai | 13/12/2026 |
| CRUDS Pembayaran (Generate, Upload Bukti, Verify) | ✅ Selesai | 13/12/2026 |
| File Storage (foto kamar dan bukti transfer) | ✅ Selesai | 13/12/2026 |
| CRUDS Keluhan | ⏳ Belum | - |
| CRUDS Pengumuman | ⏳ Belum | - |
| Dashboard | ⏳ Belum | - |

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

## Struktur Folder

```text
0224_API_KosKita/
├── Controllers/        (AuthController, KamarController, PenghuniController, PembayaranController)
├── Data/               (AppDbContext, DbSeeder)
├── Dtos/               (Request & Response DTO)
├── Models/             (Entity classes)
├── Services/           (JwtService, PasswordHasher)
├── wwwroot/uploads/    (file upload: foto kamar, bukti transfer)
├── database/           (koskita.sql)
├── appsettings.json
├── Program.cs
└── README.md
```


## Cara Menjalankan

1. Clone repo: git clone https://github.com/fadlan243/0224_API_KosKita.git

2.Import database/koskita.sql ke MySQL (XAMPP/phpMyAdmin)

3. Sesuaikan connection string di appsettings.json jika perlu

4. Jalankan: dotnet run

5. Buka Swagger di http://localhost:<port>/swagger (lihat port di terminal)

6. Login sebagai Pemilik default:

7. Email: owner@koskita.local

8. Password: Owner123!

## Endpoint

### Autentikasi (publik)
- `POST /api/auth/register` — Registrasi Pemilik
- `POST /api/auth/login` — Login
- `POST /api/auth/refresh` — Refresh Access Token
- `POST /api/auth/logout` — Logout (butuh token)

### Kamar (butuh token)
- `GET /api/kamar` — List kamar (semua role)
- `GET /api/kamar/{id}` — Detail kamar
- `POST /api/kamar` — Tambah kamar (Pemilik)
- `PUT /api/kamar/{id}` — Update kamar (Pemilik)
- `DELETE /api/kamar/{id}` — Hapus kamar (Pemilik)

### Penghuni (butuh token)
- `GET /api/penghuni` — List penghuni (Pemilik melihat semua, Penghuni melihat diri sendiri)

- `POST /api/penghuni` — Tambah penghuni + akun login (Pemilik)

- `DELETE /api/penghuni/{id}` — Keluarkan penghuni & kosongkan kamar (Pemilik)


### Pembayaran (butuh token)
- `GET /api/pembayaran` — List tagihan (Pemilik melihat semua, Penghuni melihat miliknya)

- `POST /api/pembayaran/generate` — Generate tagihan bulanan (Pemilik)

- `POST /api/pembayaran/{id}/bukti` — Upload bukti transfer (Penghuni)

- `PATCH /api/pembayaran/{id}/verify` — Verifikasi/tolak pembayaran (Pemilik)

## Dokumen

- SRS: `docs/` (di repository Mobile)
