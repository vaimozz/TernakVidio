# Quick Start Guide - TernakVidio Studio

Panduan cepat untuk memulai menggunakan TernakVidio Studio dalam 5 menit!

## 🚀 Langkah Cepat

### 1. Pastikan Prerequisites Terinstall

Sebelum memulai, pastikan sudah terinstall:
- ✅ .NET 8 SDK - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ FFmpeg - [Download](https://www.gyan.dev/ffmpeg/builds/)

**Cek instalasi:**
```cmd
dotnet --version
ffmpeg -version
```

Jika belum terinstall, ikuti panduan lengkap di [INSTALLATION.md](INSTALLATION.md)

### 2. Build & Run Aplikasi

```cmd
cd TernakVidio
dotnet restore
dotnet build
dotnet run --project TernakVidioStudio
```

Atau dengan Visual Studio:
1. Buka `TernakVidioStudio.sln`
2. Tekan `F5`

## 🎵 Cara Menggunakan

### Membuat Visualisasi Pertama Anda

#### Step 1: Load Audio
1. Klik tombol **"Load Audio File"**
2. Pilih file MP3, WAV, atau FLAC
3. File name akan muncul di panel

#### Step 2: Pilih Visualizer
Pilih tipe visualizer dari dropdown:
- 🎚️ **Bars (Vertical)** - Bar vertikal klasik
- 🎚️ **Bars (Horizontal)** - Bar horizontal
- ⭕ **Circle Spectrum** - Spektrum circular
- 〰️ **Wave** - Gelombang audio
- 🔺 **Triangle** - Pattern segitiga
- • **Dot Matrix** - Matrix titik-titik

#### Step 3: Atur Color Scheme
Pilih skema warna favorit:
- 🌈 **Rainbow** - Gradasi pelangi
- 💙 **Blue Gradient** - Biru ke cyan
- 🔴 **Red-Orange** - Merah ke orange
- 💜 **Purple-Pink** - Ungu ke pink
- 💚 **Green-Cyan** - Hijau ke cyan

#### Step 4: Sesuaikan Settings

**Bar Count** (16-128)
- Lebih sedikit = bar lebih lebar
- Lebih banyak = detail lebih tinggi

**Sensitivity** (0.1-5.0)
- Rendah = gerakan halus
- Tinggi = gerakan dramatis

**Smoothing** (0-100%)
- 0% = responsif cepat
- 100% = gerakan sangat smooth

#### Step 5: Preview
1. Klik tombol **▶ Play**
2. Lihat visualisasi di canvas kanan
3. Pause/Stop sesuai kebutuhan

#### Step 6: Export ke Video
1. Pilih resolusi (720p, 1080p, 1440p, 4K)
2. Pilih frame rate (30 FPS atau 60 FPS)
3. Klik **"Export to MP4"**
4. Pilih lokasi save file
5. Tunggu proses export selesai

## 🎨 Tips & Tricks

### Untuk Hasil Terbaik:

**Audio Quality**
- Gunakan file audio berkualitas tinggi (320kbps MP3 atau FLAC)
- Audio dengan bass yang jelas akan lebih menarik

**Visualizer Settings**
- EDM/Electronic: 64-128 bars, sensitivity 1.5-2.0
- Hip-Hop: 32-64 bars, sensitivity 1.2-1.5
- Pop/Rock: 48-96 bars, sensitivity 1.0-1.5
- Classical: 96-128 bars, sensitivity 0.8-1.2

**Color Schemes**
- Dark background + Rainbow = efek paling menarik
- Solid color + Gradient = look profesional
- Match warna dengan mood musik

**Export Settings**
- YouTube: 1080p @ 60 FPS
- Instagram: 1080p @ 30 FPS
- TikTok: 1080p @ 30 FPS
- High Quality: 4K @ 60 FPS

### Keyboard Shortcuts (Coming Soon)
- `Space` - Play/Pause
- `S` - Stop
- `E` - Export
- `Ctrl+O` - Open file
- `Ctrl+S` - Save preset

## 🎯 Preset Recommendations

### Genre-Specific Settings

**Electronic/EDM**
```
Visualizer: Circle Spectrum
Bars: 128
Color: Rainbow
Sensitivity: 1.8
Smoothing: 40%
```

**Hip-Hop/Trap**
```
Visualizer: Bars (Vertical)
Bars: 64
Color: Purple-Pink
Sensitivity: 1.5
Smoothing: 50%
```

**Rock/Metal**
```
Visualizer: Bars (Horizontal)
Bars: 96
Color: Red-Orange
Sensitivity: 1.3
Smoothing: 30%
```

**Chill/Lo-fi**
```
Visualizer: Wave
Bars: 48
Color: Blue Gradient
Sensitivity: 1.0
Smoothing: 70%
```

## ⚡ Performance Tips

### Jika Preview Lag:
1. Kurangi bar count (misal dari 128 ke 64)
2. Tutup aplikasi lain yang berat
3. Update driver graphics card

### Jika Export Lambat:
1. Gunakan resolusi lebih rendah (1080p instead of 4K)
2. Kurangi frame rate (30 FPS instead of 60)
3. Pastikan FFmpeg sudah terinstall dengan benar

## 🆘 Common Issues

**"No file loaded" error**
→ Pastikan sudah load audio file terlebih dahulu

**Visualizer tidak bergerak**
→ Cek volume audio dan sensitivity setting

**Export gagal**
→ Pastikan FFmpeg sudah terinstall dan di PATH

**Aplikasi crash saat export**
→ Cek free disk space, minimal 2GB

## 📚 Next Steps

Setelah comfortable dengan basic usage:

1. **Explore Presets** - Coba berbagai preset yang tersedia
2. **Custom Colors** - Buat color scheme sendiri
3. **Add Logo** - Tambahkan watermark/logo ke video
4. **Background Images** - Gunakan background custom
5. **Advanced Settings** - Eksperimen dengan parameter lanjutan

## 🔗 Useful Links

- [Full Installation Guide](INSTALLATION.md)
- [Detailed Documentation](README.md)
- [Troubleshooting Guide](INSTALLATION.md#troubleshooting)
- [Development Guide](DEVELOPMENT.md)

## 💡 Example Workflow

```
1. Load "my-song.mp3"
2. Select "Circle Spectrum"
3. Choose "Rainbow" colors
4. Set bars to 128
5. Sensitivity to 1.5
6. Smoothing to 50%
7. Click Play to preview
8. Adjust if needed
9. Export as 1080p @ 60 FPS
10. Share to social media! 🎉
```

---

**Selamat berkarya! 🎵🎨✨**

Jika ada pertanyaan atau menemukan bug, silakan buka issue di repository.
