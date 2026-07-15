using System;
using System.Windows;
using System.Windows.Media;
using TernakVidioStudio.Models;

namespace TernakVidioStudio.Visualizers
{
    /// <summary>
    /// Circular spectrum visualizer
    /// </summary>
    public class CircleVisualizer : IVisualizer
    {
        public string Name => "Circle Spectrum";
        
        public void Render(DrawingContext context, Size canvasSize, float[] frequencyData, VisualizerPreset preset)
        {
            if (frequencyData == null || frequencyData.Length == 0)
                return;
            
            Point center = new Point(canvasSize.Width / 2, canvasSize.Height / 2);
            double baseRadius = Math.Min(canvasSize.Width, canvasSize.Height) * 0.2;
            double maxBarLength = Math.Min(canvasSize.Width, canvasSize.Height) * 0.3;
            
            int barCount = frequencyData.Length;
            double angleStep = 360.0 / barCount;
            
            for (int i = 0; i < barCount; i++)
            {
                double angle = i * angleStep;
                double radians = angle * Math.PI / 180.0;
                
                // Calculate bar position
                double startX = center.X + baseRadius * Math.Cos(radians);
                double startY = center.Y + baseRadius * Math.Sin(radians);
                
                double barLength = frequencyData[i] * maxBarLength;
                double endX = center.X + (baseRadius + barLength) * Math.Cos(radians);
                double endY = center.Y + (baseRadius + barLength) * Math.Sin(radians);
                
                // Get color
                Color color = GetColorForBar(i, barCount, preset.ColorScheme);
                var pen = new Pen(new SolidColorBrush(color), preset.BarThickness);
                
                // Draw bar
                context.DrawLine(pen, new Point(startX, startY), new Point(endX, endY));
            }
            
            // Draw center circle
            if (preset.ShowCenterCircle)
            {
                var centerBrush = new SolidColorBrush(preset.ColorScheme.PrimaryColor);
                centerBrush.Opacity = 0.5;
                context.DrawEllipse(centerBrush, null, center, baseRadius, baseRadius);
            }
        }
        
        private Color GetColorForBar(int barIndex, int totalBars, ColorScheme scheme)
        {
            double ratio = (double)barIndex / totalBars;
            
            return scheme.Type switch
            {
                ColorSchemeType.Rainbow => GetRainbowColor(ratio),
                ColorSchemeType.Gradient => InterpolateColor(scheme.PrimaryColor, scheme.SecondaryColor, ratio),
                ColorSchemeType.Solid => scheme.PrimaryColor,
                _ => Colors.White
            };
        }
        
        private Color GetRainbowColor(double ratio)
        {
            double hue = ratio * 360;
            return ColorFromHSV(hue, 1.0, 1.0);
        }
        
        private Color ColorFromHSV(double hue, double saturation, double value)
        {
            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;
            double f = hue / 60 - Math.Floor(hue / 60);

            value = value * 255;
            byte v = Convert.ToByte(value);
            byte p = Convert.ToByte(value * (1 - saturation));
            byte q = Convert.ToByte(value * (1 - f * saturation));
            byte t = Convert.ToByte(value * (1 - (1 - f) * saturation));

            return hi switch
            {
                0 => Color.FromRgb(v, t, p),
                1 => Color.FromRgb(q, v, p),
                2 => Color.FromRgb(p, v, t),
                3 => Color.FromRgb(p, q, v),
                4 => Color.FromRgb(t, p, v),
                _ => Color.FromRgb(v, p, q)
            };
        }
        
        private Color InterpolateColor(Color color1, Color color2, double ratio)
        {
            byte r = (byte)(color1.R + (color2.R - color1.R) * ratio);
            byte g = (byte)(color1.G + (color2.G - color1.G) * ratio);
            byte b = (byte)(color1.B + (color2.B - color1.B) * ratio);
            
            return Color.FromRgb(r, g, b);
        }
        
        public void Reset()
        {
            // No state to reset
        }
    }
}
