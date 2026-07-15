using System.Windows.Media;

namespace TernakVidioStudio.Models
{
    public enum ColorSchemeType
    {
        Solid,
        Gradient,
        Rainbow,
        Custom
    }
    
    /// <summary>
    /// Defines color scheme for visualizers
    /// </summary>
    public class ColorScheme
    {
        public ColorSchemeType Type { get; set; }
        public Color PrimaryColor { get; set; }
        public Color SecondaryColor { get; set; }
        public Color[] CustomColors { get; set; }
        
        public ColorScheme()
        {
            Type = ColorSchemeType.Rainbow;
            PrimaryColor = Colors.Blue;
            SecondaryColor = Colors.Cyan;
            CustomColors = Array.Empty<Color>();
        }
        
        public static ColorScheme Rainbow => new ColorScheme
        {
            Type = ColorSchemeType.Rainbow
        };
        
        public static ColorScheme BlueGradient => new ColorScheme
        {
            Type = ColorSchemeType.Gradient,
            PrimaryColor = Color.FromRgb(33, 150, 243),
            SecondaryColor = Color.FromRgb(3, 218, 198)
        };
        
        public static ColorScheme RedOrange => new ColorScheme
        {
            Type = ColorSchemeType.Gradient,
            PrimaryColor = Color.FromRgb(244, 67, 54),
            SecondaryColor = Color.FromRgb(255, 152, 0)
        };
        
        public static ColorScheme PurplePink => new ColorScheme
        {
            Type = ColorSchemeType.Gradient,
            PrimaryColor = Color.FromRgb(156, 39, 176),
            SecondaryColor = Color.FromRgb(233, 30, 99)
        };
        
        public static ColorScheme GreenCyan => new ColorScheme
        {
            Type = ColorSchemeType.Gradient,
            PrimaryColor = Color.FromRgb(76, 175, 80),
            SecondaryColor = Color.FromRgb(0, 188, 212)
        };
    }
}
