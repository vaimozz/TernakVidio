namespace TernakVidioStudio.Models
{
    /// <summary>
    /// Configuration preset for visualizer appearance and behavior
    /// </summary>
    public class VisualizerPreset
    {
        public string Name { get; set; }
        public ColorScheme ColorScheme { get; set; }
        public int BarCount { get; set; }
        public double BarSpacing { get; set; }
        public double BarThickness { get; set; }
        public bool RoundedCorners { get; set; }
        public bool ShowReflection { get; set; }
        public bool ShowCenterCircle { get; set; }
        public float Sensitivity { get; set; }
        public float Smoothing { get; set; }
        public string BackgroundType { get; set; }
        public string? BackgroundImagePath { get; set; }
        
        public VisualizerPreset()
        {
            Name = "Default";
            ColorScheme = ColorScheme.Rainbow;
            BarCount = 64;
            BarSpacing = 2;
            BarThickness = 3;
            RoundedCorners = true;
            ShowReflection = false;
            ShowCenterCircle = true;
            Sensitivity = 1.0f;
            Smoothing = 0.5f;
            BackgroundType = "Solid";
            BackgroundImagePath = null;
        }
        
        public static VisualizerPreset Default => new VisualizerPreset();
        
        public static VisualizerPreset Minimal => new VisualizerPreset
        {
            Name = "Minimal",
            ColorScheme = ColorScheme.BlueGradient,
            BarCount = 32,
            BarSpacing = 4,
            RoundedCorners = false,
            ShowReflection = false
        };
        
        public static VisualizerPreset Retro => new VisualizerPreset
        {
            Name = "Retro",
            ColorScheme = ColorScheme.Rainbow,
            BarCount = 16,
            BarSpacing = 8,
            RoundedCorners = false,
            ShowReflection = true
        };
        
        public static VisualizerPreset Modern => new VisualizerPreset
        {
            Name = "Modern",
            ColorScheme = ColorScheme.PurplePink,
            BarCount = 128,
            BarSpacing = 1,
            RoundedCorners = true,
            ShowReflection = false
        };
    }
}
