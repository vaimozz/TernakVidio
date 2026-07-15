# Panduan Instalasi TernakVidio Studio

## Prerequisites

### 1. Install .NET 8 SDK

#### Windows:
1. Download .NET 8 SDK dari: https://dotnet.microsoft.com/download/dotnet/8.0
2. Jalankan installer `dotnet-sdk-8.0.xxx-win-x64.exe`
3. Ikuti wizard instalasi
4. Verifikasi instalasi dengan membuka Command Prompt dan jalankan:
   ```cmd
   dotnet --version
   ```
   Seharusnya muncul versi 8.0.xxx

### 2. Install Visual Studio 2022

#### Opsi A: Visual Studio Community (Gratis)
1. Download dari: https://visualstudio.microsoft.com/downloads/
2. Install dengan workload:
   - ✅ .NET desktop development
   - ✅ Desktop development with C++
3. Pastikan komponen berikut tercentang:
   - .NET 8.0 Runtime
   - WPF Designer
   - NuGet package manager

#### Opsi B: Visual Studio Code (Alternatif Ringan)
1. Download dari: https://code.visualstudio.com/
2. Install extension:
   - C# Dev Kit
   - .NET Install Tool

### 3. Install FFmpeg

FFmpeg diperlukan untuk export video.

#### Windows:
1. Download FFmpeg build dari: https://www.gyan.dev/ffmpeg/builds/
   - Pilih "ffmpeg-release-essentials.zip"
2. Extract ke folder, contoh: `C:\ffmpeg`
3. Tambahkan ke PATH:
   - Buka "Edit the system environment variables"
   - Klik "Environment Variables"
   - Di "System variables", pilih "Path" dan klik "Edit"
   - Klik "New" dan tambahkan: `C:\ffmpeg\bin`
   - Klik "OK" untuk semua dialog
4. Verifikasi dengan membuka Command Prompt baru:
   ```cmd
   ffmpeg -version
   ```

## Setup Project

### 1. Clone atau Download Project

```cmd
cd C:\Users\[YourUsername]\Desktop
cd TernakVidio
```

### 2. Restore NuGet Packages

Buka Command Prompt di folder project dan jalankan:

```cmd
dotnet restore
```

Atau bisa juga dengan Visual Studio:
- Buka `TernakVidioStudio.sln`
- Right-click pada Solution → "Restore NuGet Packages"

### 3. Build Project

#### Via Command Line:
```cmd
dotnet build
```

#### Via Visual Studio:
- Tekan `Ctrl+Shift+B` atau
- Menu: Build → Build Solution

### 4. Run Project

#### Via Command Line:
```cmd
dotnet run --project TernakVidioStudio
```

#### Via Visual Studio:
- Tekan `F5` untuk debug mode
- Tekan `Ctrl+F5` untuk run tanpa debug

## Troubleshooting

### Error: "The command could not be loaded"
**Solusi**: Install .NET 8 SDK dari langkah 1.

### Error: "No .NET SDKs were found"
**Solusi**: 
1. Install .NET 8 SDK
2. Restart Command Prompt/Terminal
3. Cek PATH environment variable

### Error: Package restore failed
**Solusi**:
```cmd
dotnet nuget locals all --clear
dotnet restore --force
```

### Error: FFmpeg not found
**Solusi**:
1. Pastikan FFmpeg sudah di-extract dan PATH sudah benar
2. Restart Command Prompt
3. Test dengan: `ffmpeg -version`

### Error: WPF designer error
**Solusi**:
1. Pastikan Visual Studio sudah install "WPF Designer" component
2. Restart Visual Studio
3. Clean dan Rebuild solution

### Performance Issues
**Solusi**:
1. Pastikan hardware acceleration aktif
2. Update driver graphics card
3. Tutup aplikasi lain yang berat

## Verifikasi Instalasi

Jalankan checklist ini untuk memastikan semua terinstall dengan benar:

- [ ] `dotnet --version` menampilkan versi 8.0.x
- [ ] `ffmpeg -version` menampilkan informasi FFmpeg
- [ ] Project bisa di-build tanpa error
- [ ] Aplikasi bisa dijalankan dan window muncul
- [ ] Bisa load file audio (MP3/WAV)
- [ ] Preview visualizer berfungsi

## Next Steps

Setelah instalasi berhasil, lihat:
- [README.md](README.md) - Dokumentasi utama
- [USAGE.md](USAGE.md) - Cara menggunakan aplikasi
- [DEVELOPMENT.md](DEVELOPMENT.md) - Guide untuk development

## Bantuan Tambahan

Jika masih mengalami masalah:
1. Cek dokumentasi resmi .NET: https://learn.microsoft.com/dotnet/
2. Cek dokumentasi FFmpeg: https://ffmpeg.org/documentation.html
3. Buka issue di repository project

## Minimum System Requirements

- **OS**: Windows 10/11 (64-bit)
- **RAM**: 8 GB (16 GB recommended)
- **CPU**: Intel i5 / AMD Ryzen 5 atau lebih tinggi
- **GPU**: DirectX 11 compatible (untuk hardware acceleration)
- **Storage**: 2 GB free space
- **.NET**: 8.0 SDK atau lebih tinggi
- **Display**: 1920x1080 resolution recommended
