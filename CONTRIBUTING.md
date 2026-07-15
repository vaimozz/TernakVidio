# Contributing to TernakVidio Studio

🎉 Thank you for considering contributing to TernakVidio Studio!

## How to Contribute

### Reporting Bugs

Before creating bug reports, please check existing issues. When creating a bug report, include:

- Clear title and description
- Steps to reproduce
- Expected vs actual behavior
- Screenshots if applicable
- Your environment (OS, .NET version, app version)

### Suggesting Features

Feature requests are welcome! Please:

- Check if the feature already exists or is planned
- Describe the use case clearly
- Explain why this feature would be useful
- Consider including mockups or examples

### Pull Requests

1. **Fork the repository**
2. **Create a feature branch**
   ```bash
   git checkout -b feature/amazing-feature
   ```

3. **Make your changes**
   - Follow the existing code style
   - Add XML documentation comments
   - Update documentation if needed
   - Add tests if applicable

4. **Commit your changes**
   ```bash
   git commit -m "feat: add amazing feature"
   ```
   
   Use conventional commit format:
   - `feat:` - New feature
   - `fix:` - Bug fix
   - `docs:` - Documentation changes
   - `style:` - Code style changes
   - `refactor:` - Code refactoring
   - `test:` - Adding tests
   - `chore:` - Maintenance tasks

5. **Push to your fork**
   ```bash
   git push origin feature/amazing-feature
   ```

6. **Open a Pull Request**
   - Provide clear description of changes
   - Reference related issues
   - Include screenshots for UI changes

## Development Setup

1. Install prerequisites:
   - .NET 8 SDK
   - Visual Studio 2022 or VS Code
   - FFmpeg (optional, for video export)

2. Clone and setup:
   ```bash
   git clone https://github.com/vaimozz/TernakVidio.git
   cd TernakVidio
   setup.bat
   ```

3. Build and run:
   ```bash
   dotnet build
   dotnet run --project TernakVidioStudio
   ```

## Code Style

- Follow [Microsoft C# Coding Conventions](https://docs.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use meaningful variable names
- Add XML documentation for public APIs
- Keep methods small and focused
- Write unit tests for new features

### Example:

```csharp
/// <summary>
/// Analyzes audio samples using FFT
/// </summary>
/// <param name="samples">Audio samples to analyze</param>
/// <param name="sensitivity">Amplitude multiplier (default: 1.0)</param>
public void Analyze(float[] samples, float sensitivity = 1.0f)
{
    // Implementation
}
```

## Project Structure

```
TernakVidioStudio/
├── Core/          # Audio processing
├── Visualizers/   # Visualization implementations
├── Models/        # Data models
├── Rendering/     # Rendering engine
├── ViewModels/    # MVVM ViewModels
├── Views/         # UI components
└── Utils/         # Helper utilities
```

## Testing

- Write unit tests for new features
- Ensure existing tests pass
- Test on different Windows versions if possible
- Test with various audio file formats

## Documentation

- Update README.md for major changes
- Add code comments for complex logic
- Update CHANGELOG.md
- Add examples in documentation files

## Questions?

- Check [DEVELOPMENT.md](DEVELOPMENT.md) for architecture details
- Open a discussion on GitHub
- Read existing documentation

## Code of Conduct

- Be respectful and constructive
- Welcome newcomers
- Focus on the project goals
- Help others learn

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

**Thank you for contributing! 🎵✨**
