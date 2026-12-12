# KosKita API

Backend ASP.NET Core Web API untuk aplikasi KosKita.

## Teknologi
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core (Pomelo MySQL)
- JWT Authentication
- Swagger

## Progress

| Pertemuan | Tanggal | Fitur | Status |
|-----------|---------|-------|--------|
| 9 | 13/12/2026 | Setup project + Auth (Register, Login, Refresh, Logout) | ✅ |

Legend: ✅ Selesai · 🚧 Sedang dikerjakan · ⏳ Belum

## Cara Menjalankan
1. Import `database/koskita.sql` ke MySQL (XAMPP).
2. Sesuaikan connection string di `appsettings.json`.
3. `dotnet run` → buka Swagger di port yang tertera di terminal.