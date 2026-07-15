# TernakVidio Studio - Music Visualizer

Aplikasi desktop untuk membuat visualisasi musik profesional dengan berbagai preset dan export ke video.

## 🚀 Stack Teknologi

### 1. Framework & UI
- **C# dengan .NET 8 (WPF)** - UI desktop native dengan kontrol yang kaya
- **WPF Canvas** - Rendering 2D untuk visualisasi
- **SkiaSharp** - Graphics rendering berkinerja tinggi

### 2. Audio Processing
- **NAudio** - Audio capture, decode MP3/WAV, WASAPI Loopback
- **MathNet.Numerics** - FFT untuk analisis frekuensi spektrum

### 3. Visual Rendering
- **WPF Canvas/SkiaSharp** - Rendering 2D (bars, circle, wave)
- **OpenTK/OpenGL** (opsional) - Rendering 3D advanced

### 4. Video Export
- **FFmpeg** - Video encoding dan export
- **Xabe.FFmpeg** - Wrapper C# untuk FFmpeg

### 5. Asset Management
- **JSON** - Konfigurasi preset, warna, animasi
- **File System** - Penyimpanan logo, background, template

## 📋 Prerequisites

### Instalasi .NET 8 SDK
1. Download dari: https://dotnet.microsoft.com/download/dotnet/8.0
2. Jalankan installer dan ikuti instruksi
3. Verifikasi instalasi:
   ```bash
   dotnet --version
   ```

### Instalasi FFmpeg
1. Download dari: https://www.gyan.dev/ffmpeg/builds/
2. Extract ke folder (contoh: `C:\ffmpeg`)
3. Tambahkan ke PATH environment variable
4. Verifikasi:
   ```bash
   ffmpeg -version
   ```

## 🏗️ Struktur Proyek

```
TernakVidioStudio/
├── TernakVidioStudio.sln
├── TernakVidioStudio/
│   ├── TernakVidioStudio.csproj
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── Core/
│   │   ├── AudioAnalyzer.cs          # FFT & spektrum analysis
│   │   ├── AudioCapture.cs           # WASAPI Loopback capture
│   │   ├── AudioPlayer.cs            # Play audio file
│   │   └── FrequencyBand.cs          # Band data model
│   ├── Visualizers/
│   │   ├── IVisualizer.cs            # Interface untuk semua visualizer
│   │   ├── BarVisualizer.cs          # Bar/Column visualizer
│   │   ├── CircleVisualizer.cs       # Circle spectrum
│   │   ├── WaveVisualizer.cs         # Waveform
│   │   ├── TriangleVisualizer.cs     # Triangle pattern
│   │   └── DotMatrixVisualizer.cs    # Dot matrix style
│   ├── Rendering/
│   │   ├── VisualizerRenderer.cs     # Main renderer
│   │   ├── FrameCapture.cs           # Capture frames untuk video
│   │   └── VideoExporter.cs          # FFmpeg video export
│   ├── Models/
│   │   ├── VisualizerPreset.cs       # Preset configuration
│   │   ├── ColorScheme.cs            # Color palette
│   │   ├── LogoSettings.cs           # Logo positioning
│   │   └── ExportSettings.cs         # Video export settings
│   ├── ViewModels/
│   │   ├── MainViewModel.cs          # MVVM ViewModel
│   │   └── PresetViewModel.cs        # Preset management
│   ├── Views/
│   │   ├── ControlPanel.xaml         # Panel kontrol kiri
│   │   ├── VisualizerCanvas.xaml     # Canvas preview
│   │   └── ExportDialog.xaml         # Dialog export video
│   ├── Assets/
│   │   ├── Presets/                  # JSON preset files
│   │   ├── Logos/                    # Logo images
│   │   └── Backgrounds/              # Background images
│   └── Utils/
│       ├── ColorHelper.cs            # Color utilities
│       └── MathHelper.cs             # Math utilities
└── README.md
```

## 🎨 Fitur Utama

### 1. Audio Input
- ✅ Load file MP3, WAV, FLAC
- ✅ WASAPI Loopback (capture audio system)
- ✅ Real-time preview dengan playback control

### 2. Visualizer Presets
- ✅ **Bars** - Classic spectrum bars (vertical/horizontal)
- ✅ **Circle** - Circular spectrum
- ✅ **Wave** - Waveform visualization
- ✅ **Triangle** - Triangle pattern
- ✅ **Dot Matrix** - Dot-based visualization
- ✅ **Logo Spectrum** - Logo dengan efek spektrum

### 3. Customization
- ✅ Color schemes (gradient, solid, rainbow)
- ✅ Bar count & sensitivity
- ✅ Smoothing & animation speed
- ✅ Background (solid, gradient, image)
- ✅ Logo positioning & effects

### 4. Export
- ✅ Export ke MP4 (H.264)
- ✅ Resolution presets (720p, 1080p, 4K)
- ✅ Frame rate control (30/60 FPS)
- ✅ Bitrate settings

## 🔧 Setup Development

1. Clone repository
2. Open `TernakVidioStudio.sln` di Visual Studio 2022
3. Restore NuGet packages
4. Build & Run (F5)

## 📦 Dependencies (NuGet Packages)

```xml
<PackageReference Include="NAudio" Version="2.2.1" />
<PackageReference Include="NAudio.Wasapi" Version="2.2.1" />
<PackageReference Include="MathNet.Numerics" Version="5.0.0" />
<PackageReference Include="SkiaSharp" Version="2.88.6" />
<PackageReference Include="SkiaSharp.Views.WPF" Version="2.88.6" />
<PackageReference Include="Xabe.FFmpeg" Version="5.2.6" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

## 🎯 Roadmap

### Phase 1 - Core (Week 1-2)
- [x] Setup project structure
- [ ] Audio file loading & playback (NAudio)
- [ ] FFT analysis & frequency bands
- [ ] Basic bar visualizer

### Phase 2 - Visualizers (Week 3-4)
- [ ] Circle visualizer
- [ ] Wave visualizer
- [ ] Triangle visualizer
- [ ] Dot matrix visualizer
- [ ] Color scheme system

### Phase 3 - UI/UX (Week 5-6)
- [ ] Control panel design
- [ ] Real-time preview
- [ ] Preset system (save/load)
- [ ] Logo management

### Phase 4 - Export (Week 7-8)
- [ ] Frame capture system
- [ ] FFmpeg integration
- [ ] Export dialog
- [ ] Progress tracking

### Phase 5 - Polish (Week 9-10)
- [ ] Performance optimization
- [ ] Error handling
- [ ] User documentation
- [ ] Testing

## 📝 License

Copyright © 2026 TernakVidio Studio by : Vaimoz

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
