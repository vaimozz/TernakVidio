# Changelog

All notable changes to TernakVidio Studio will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Planned Features
- Wave visualizer implementation
- Triangle visualizer implementation
- Dot matrix visualizer implementation
- Video export functionality
- Preset save/load system
- Logo overlay system
- Background customization
- Real-time preview rendering

## [0.1.0] - 2026-07-16

### Added
- Initial project structure
- WPF UI layout with modern design
- Audio processing core classes:
  - AudioPlayer with NAudio integration
  - AudioAnalyzer with FFT support
  - AudioCapture for WASAPI Loopback
  - FrequencyBand data model
- Visualizer framework:
  - IVisualizer interface
  - BarVisualizer (vertical/horizontal)
  - CircleVisualizer (circular spectrum)
- Data models:
  - ColorScheme with predefined palettes
  - VisualizerPreset for configuration
  - ExportSettings for video output
  - LogoSettings for overlay
- Asset management:
  - JSON preset system
  - Sample presets (default, modern-blue, retro)
- Documentation:
  - Comprehensive README
  - Installation guide
  - Quick start guide
  - Development guide
  - Project summary
- Build scripts:
  - Setup batch script
  - Release build script
  - Publish script
- NuGet packages configuration:
  - NAudio 2.2.1
  - MathNet.Numerics 5.0.0
  - SkiaSharp 2.88.6
  - Xabe.FFmpeg 5.2.6
  - Newtonsoft.Json 13.0.3
  - CommunityToolkit.Mvvm 8.2.2

### Technical Details
- Target Framework: .NET 8.0 Windows
- UI Framework: WPF
- Audio: NAudio + MathNet.Numerics
- Graphics: WPF Canvas + SkiaSharp
- Video: FFmpeg

## [0.0.1] - 2026-07-16

### Added
- Project initialization
- Basic folder structure
- Git repository setup

---

## Version History

### Version Numbering
- **MAJOR** version for incompatible API changes
- **MINOR** version for new functionality (backwards compatible)
- **PATCH** version for bug fixes (backwards compatible)

### Release Notes Template

```markdown
## [X.Y.Z] - YYYY-MM-DD

### Added
- New features

### Changed
- Changes in existing functionality

### Deprecated
- Soon-to-be removed features

### Removed
- Removed features

### Fixed
- Bug fixes

### Security
- Security vulnerabilities fixed
```

---

## Upcoming Releases

### v0.2.0 (Planned - Week 2-3)
- Complete all visualizer implementations
- Real-time rendering engine
- Basic audio playback integration
- Preset loading system

### v0.3.0 (Planned - Week 4-5)
- Enhanced UI/UX
- Preset save functionality
- Logo overlay system
- Background customization

### v0.4.0 (Planned - Week 6-7)
- FFmpeg video export
- Export progress tracking
- Quality presets
- Frame rate options

### v1.0.0 (Planned - Week 8-10)
- All core features complete
- Performance optimization
- Bug fixes
- User testing feedback incorporated
- Production ready

---

[Unreleased]: https://github.com/ternakvideo/studio/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/ternakvideo/studio/releases/tag/v0.1.0
[0.0.1]: https://github.com/ternakvideo/studio/releases/tag/v0.0.1
