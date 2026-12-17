# AgateLearn — Game 2D Mini (Unity)

Mini game 2D sederhana yang dibuat dengan Unity (2D Built-in Render Pipeline) dan C# sebagai hasil belajar Fase 2.

## Kontrol
- **W / A / S / D** atau **Tombol Panah**: Menggerakkan `Player` ke atas, kiri, bawah, dan kanan.

## Fitur
- **Gerak 2D Stabil (`Time.deltaTime`):** Pergerakan player halus dan konsisten di berbagai frame rate.
- **Spawn & Koleksi Koin:** Koin (`Coin` prefab) di-spawn secara acak di dalam area kamera saat mulai; menyentuh koin akan menambah **Skor +1** di UI dan menghapus koin.
- **Enemy & HP:** Menabrak musuh merah (`Enemy`) mengurangi HP sebanyak 20 (`hp` awal 100).
- **UI Skor & Game Over:** Menampilkan skor secara real-time dan memunculkan teks **`GAME OVER`** saat `hp <= 0`.

## Struktur Script (`Assets/Scripts/`)
- `PlayerController.cs` — Input gerak player, deteksi tabrakan musuh, dan spawn koin.
- `Coin.cs` — Deteksi trigger koin, tambah skor, dan `Destroy` koin.
- `GameManager.cs` — Mengelola tampilan skor (`ScoreText`) dan layar `GameOverText`.
