# Development Guide - TernakVidio Studio

Panduan untuk developer yang ingin berkontribusi atau memodifikasi TernakVidio Studio.

## 📋 Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Project Structure](#project-structure)
3. [Core Components](#core-components)
4. [Adding New Visualizers](#adding-new-visualizers)
5. [Adding New Features](#adding-new-features)
6. [Testing](#testing)
7. [Building & Deployment](#building--deployment)
8. [Contributing](#contributing)

## 🏗️ Architecture Overview

TernakVidio Studio menggunakan arsitektur **MVVM (Model-View-ViewModel)** dengan WPF:

```
┌─────────────────────────────────────────────────┐
│                   UI Layer (XAML)                │
│              MainWindow, Controls                │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│            ViewModel Layer (MVVM)                │
│          MainViewModel, PresetViewModel          │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│              Business Logic Layer                │
│   AudioPlayer, AudioAnalyzer, AudioCapture       │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│              Rendering Layer                     │
│    Visualizers, VisualizerRenderer               │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│              Export Layer                        │
│       FFmpeg Integration, VideoExporter          │
└──────────────────────────────────────────────────┘
```

### Key Design Patterns

1. **Strategy Pattern** - IVisualizer interface untuk berbagai tipe visualizer
2. **Observer Pattern** - Events untuk audio data, playback changes
3. **Factory Pattern** - Creating visualizers based on type
4. **Singleton Pattern** - Application settings, FFmpeg configuration

## 📁 Project Structure

```
TernakVidioStudio/
├── Core/                      # Audio processing
│   ├── AudioAnalyzer.cs       # FFT & frequency analysis
│   ├── AudioPlayer.cs         # Playback control
│   ├── AudioCapture.cs        # WASAPI Loopback
│   └── FrequencyBand.cs       # Data model
│
├── Visualizers/               # Visualization engines
│   ├── IVisualizer.cs         # Interface
│   ├── BarVisualizer.cs       # Bar/column type
│   ├── CircleVisualizer.cs    # Circular spectrum
│   ├── WaveVisualizer.cs      # Waveform
│   ├── TriangleVisualizer.cs  # Triangle pattern
│   └── DotMatrixVisualizer.cs # Dot matrix
│
├── Rendering/                 # Frame rendering & export
│   ├── VisualizerRenderer.cs  # Main renderer
│   ├── FrameCapture.cs        # Capture frames
│   └── VideoExporter.cs       # FFmpeg wrapper
│
├── Models/                    # Data models
│   ├── VisualizerPreset.cs    # Preset configuration
│   ├── ColorScheme.cs         # Color definitions
│   ├── LogoSettings.cs        # Logo overlay
│   └── ExportSettings.cs      # Export config
│
├── ViewModels/                # MVVM ViewModels
│   ├── MainViewModel.cs       # Main window VM
│   └── PresetViewModel.cs     # Preset management
│
├── Views/                     # UI Components
│   ├── ControlPanel.xaml      # Left control panel
│   ├── VisualizerCanvas.xaml  # Preview canvas
│   └── ExportDialog.xaml      # Export dialog
│
├── Assets/                    # Static resources
│   ├── Presets/               # JSON preset files
│   ├── Logos/                 # Logo images
│   └── Backgrounds/           # Background images
│
└── Utils/                     # Helper utilities
    ├── ColorHelper.cs         # Color operations
    └── MathHelper.cs          # Math utilities
```

## 🔧 Core Components

### 1. AudioAnalyzer

Melakukan FFT analysis pada audio data:

```csharp
var analyzer = new AudioAnalyzer(
    bandCount: 64,      // Number of frequency bands
    fftSize: 4096,      // FFT resolution
    sampleRate: 44100   // Audio sample rate
);

// Analyze samples
analyzer.Analyze(samples, sensitivity: 1.0f, smoothing: 0.5f);

// Get normalized amplitudes
float[] amplitudes = analyzer.GetNormalizedAmplitudes(useSmoothed: true);
```

**Key Methods:**
- `Analyze()` - Perform FFT and update bands
- `GetNormalizedAmplitudes()` - Get 0-1 range amplitudes
- `ApplyHammingWindow()` - Reduce spectral leakage

### 2. AudioPlayer

Handle audio playback dengan NAudio:

```csharp
var player = new AudioPlayer();

// Load file
player.Load("song.mp3");

// Playback control
player.Play();
player.Pause();
player.Stop();

// Seek
player.Seek(TimeSpan.FromSeconds(30));

// Get samples for visualization
float[] samples = player.GetAudioSamples(4096);
```

### 3. Visualizers

Implement `IVisualizer` interface:

```csharp
public interface IVisualizer
{
    string Name { get; }
    void Render(DrawingContext context, Size canvasSize, 
                float[] frequencyData, VisualizerPreset preset);
    void Reset();
}
```

## 🎨 Adding New Visualizers

### Step 1: Create Visualizer Class

```csharp
using System.Windows;
using System.Windows.Media;
using TernakVidioStudio.Models;

namespace TernakVidioStudio.Visualizers
{
    public class MyCustomVisualizer : IVisualizer
    {
        public string Name => "My Custom Visualizer";
        
        public void Render(DrawingContext context, Size canvasSize, 
                          float[] frequencyData, VisualizerPreset preset)
        {
            // Your rendering logic here
            for (int i = 0; i < frequencyData.Length; i++)
            {
                float amplitude = frequencyData[i];
                
                // Draw something based on amplitude
                // Use context.DrawLine(), DrawRectangle(), etc.
            }
        }
        
        public void Reset()
        {
            // Reset any state variables
        }
    }
}
```

### Step 2: Register Visualizer

Di `MainWindow.xaml.cs`, tambahkan ke dictionary:

```csharp
private Dictionary<string, IVisualizer> _visualizers = new()
{
    { "Bars", new BarVisualizer() },
    { "Circle", new CircleVisualizer() },
    { "MyCustom", new MyCustomVisualizer() } // Add here
};
```

### Step 3: Add to UI

Di `MainWindow.xaml`, tambahkan ComboBoxItem:

```xml
<ComboBox x:Name="VisualizerTypeCombo">
    <ComboBoxItem Content="Bars (Vertical)"/>
    <ComboBoxItem Content="My Custom Visualizer"/>
</ComboBox>
```

### Example: Simple Line Visualizer

```csharp
public class LineVisualizer : IVisualizer
{
    public string Name => "Line Wave";
    
    public void Render(DrawingContext context, Size canvasSize, 
                      float[] frequencyData, VisualizerPreset preset)
    {
        double width = canvasSize.Width;
        double height = canvasSize.Height;
        double centerY = height / 2;
        
        var points = new List<Point>();
        
        for (int i = 0; i < frequencyData.Length; i++)
        {
            double x = (i / (double)frequencyData.Length) * width;
            double y = centerY - (frequencyData[i] * height * 0.4);
            points.Add(new Point(x, y));
        }
        
        // Draw polyline
        var geometry = new PathGeometry();
        var figure = new PathFigure { StartPoint = points[0] };
        
        for (int i = 1; i < points.Count; i++)
        {
            figure.Segments.Add(new LineSegment(points[i], true));
        }
        
        geometry.Figures.Add(figure);
        
        var pen = new Pen(new SolidColorBrush(preset.ColorScheme.PrimaryColor), 3);
        context.DrawGeometry(null, pen, geometry);
    }
    
    public void Reset() { }
}
```

## 🚀 Adding New Features

### Example: Add Blur Effect

1. **Create Effect Class:**

```csharp
// Utils/BlurEffect.cs
public class BlurEffect
{
    public static void ApplyBlur(DrawingContext context, 
                                 Rect bounds, double radius)
    {
        var blur = new BlurBitmapEffect
        {
            Radius = radius,
            KernelType = KernelType.Gaussian
        };
        
        // Apply blur effect
    }
}
```

2. **Add to Preset Model:**

```csharp
// Models/VisualizerPreset.cs
public class VisualizerPreset
{
    // ... existing properties ...
    
    public bool EnableBlur { get; set; }
    public double BlurRadius { get; set; }
}
```

3. **Add UI Control:**

```xml
<!-- MainWindow.xaml -->
<CheckBox x:Name="BlurCheckbox" Content="Enable Blur"/>
<Slider x:Name="BlurSlider" Minimum="0" Maximum="10" Value="5"/>
```

4. **Integrate in Renderer:**

```csharp
// Rendering logic
if (preset.EnableBlur)
{
    BlurEffect.ApplyBlur(context, bounds, preset.BlurRadius);
}
```

## 🧪 Testing

### Unit Testing

```csharp
using Xunit;

public class AudioAnalyzerTests
{
    [Fact]
    public void Analyze_WithValidSamples_UpdatesFrequencyBands()
    {
        // Arrange
        var analyzer = new AudioAnalyzer(bandCount: 32);
        var samples = GenerateTestSamples(4096);
        
        // Act
        analyzer.Analyze(samples, sensitivity: 1.0f, smoothing: 0.5f);
        
        // Assert
        var amplitudes = analyzer.GetNormalizedAmplitudes();
        Assert.All(amplitudes, a => Assert.InRange(a, 0f, 1f));
    }
    
    private float[] GenerateTestSamples(int count)
    {
        var samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            samples[i] = (float)Math.Sin(2 * Math.PI * 440 * i / 44100);
        }
        return samples;
    }
}
```

### Performance Testing

```csharp
using BenchmarkDotNet.Attributes;

public class VisualizerBenchmarks
{
    private BarVisualizer _visualizer;
    private float[] _testData;
    
    [GlobalSetup]
    public void Setup()
    {
        _visualizer = new BarVisualizer();
        _testData = new float[128];
    }
    
    [Benchmark]
    public void RenderBars_128Bars()
    {
        // Benchmark rendering performance
    }
}
```

## 📦 Building & Deployment

### Debug Build

```cmd
dotnet build --configuration Debug
```

### Release Build

```cmd
dotnet build --configuration Release
```

### Publish Self-Contained

```cmd
dotnet publish -c Release -r win-x64 --self-contained true
```

### Create Installer (Coming Soon)

Using WiX Toolset atau Inno Setup.

## 🤝 Contributing

### Branch Strategy

- `main` - Stable release
- `develop` - Development branch
- `feature/*` - New features
- `bugfix/*` - Bug fixes

### Commit Convention

```
feat: Add circle visualizer
fix: Fix memory leak in audio analyzer
docs: Update installation guide
style: Format code according to guidelines
refactor: Refactor renderer architecture
test: Add unit tests for audio player
perf: Optimize FFT performance
```

### Pull Request Process

1. Fork repository
2. Create feature branch
3. Write tests
4. Update documentation
5. Submit PR with clear description

### Code Style

- Follow Microsoft C# Coding Conventions
- Use meaningful variable names
- Add XML documentation comments
- Keep methods small and focused
- Use async/await for I/O operations

```csharp
/// <summary>
/// Analyzes audio samples using FFT
/// </summary>
/// <param name="samples">Audio samples to analyze</param>
/// <param name="sensitivity">Amplitude multiplier</param>
public void Analyze(float[] samples, float sensitivity = 1.0f)
{
    // Implementation
}
```

## 🔍 Debugging Tips

### Debug Audio Analysis

```csharp
// Log frequency band values
foreach (var band in analyzer.FrequencyBands)
{
    Debug.WriteLine($"Band {band.BandIndex}: {band.Amplitude:F3}");
}
```

### Debug Rendering

```csharp
// Draw debug info on canvas
context.DrawText(
    new FormattedText($"FPS: {fps}", 
        CultureInfo.CurrentCulture, 
        FlowDirection.LeftToRight,
        new Typeface("Arial"), 12, Brushes.White),
    new Point(10, 10)
);
```

### Performance Profiling

Use Visual Studio Profiler:
1. Debug → Performance Profiler
2. Select "CPU Usage" and "Memory Usage"
3. Start analysis
4. Identify bottlenecks

## 📚 Resources

### Documentation
- [WPF Documentation](https://docs.microsoft.com/wpf/)
- [NAudio Documentation](https://github.com/naudio/NAudio)
- [FFmpeg Documentation](https://ffmpeg.org/documentation.html)
- [MathNet.Numerics](https://numerics.mathdotnet.com/)

### Learning Resources
- [WPF Tutorial](https://wpf-tutorial.com/)
- [MVVM Pattern](https://docs.microsoft.com/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- [Audio Programming](https://www.dspguide.com/)

---

**Happy coding! 🚀**
