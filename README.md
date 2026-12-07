# Roll-a-Ball

Game 3D sederhana dari tutorial Unity Learn "3D Beginner Game: Roll-a-Ball".
Gulingkan bola biru untuk mengambil 12 pickup kuning sambil menghindari musuh merah yang mengejar.

- Unity: 6000.6.2f1 (Unity 6), template Universal 3D
- Scene utama: `Assets/Scenes/MiniGame.unity`

## Cara menjalankan
1. Buka folder project ini lewat Unity Hub (Add > Add project from disk) dengan Unity 6.
2. Tunggu Unity selesai mengimpor, lalu buka `Assets/Scenes/MiniGame.unity`.
3. Tekan Play.

## Kontrol
WASD atau tombol panah untuk menggerakkan bola.

## Aturan permainan
- Ambil semua 12 pickup untuk menang ("You Win!").
- Jika musuh menabrak bola, kalah ("You Lose!").
- Jika waktu habis sebelum semua pickup terambil, kalah ("Waktu Habis!").

## Isi arena
- Dinding arena setinggi 3 unit.
- Rintangan: 2 balok dan 1 ramp. Musuh menghindarinya lewat NavMesh.
- Safe zone 4x4 di tengah (area hijau). Musuh tidak bisa masuk, bola bebas keluar-masuk.

## Modifikasi sendiri: timer hitung mundur
Script `GameTimer.cs` menambahkan timer 60 detik di pojok kanan atas.
Jika waktu habis sebelum semua pickup terambil, permainan berhenti dan tampil "Waktu Habis!".

## Tambahan di luar tutorial
Rintangan dan ramp, dinding yang lebih tinggi, serta safe zone di tengah.

## Script
- `PlayerController.cs`: gerak bola, hitung pickup, teks menang/kalah
- `CameraController.cs`: kamera mengikuti bola
- `Rotator.cs`: pickup berputar
- `EnemyController.cs`: musuh mengejar pemain (AI Navigation)
- `GameTimer.cs`: timer hitung mundur
