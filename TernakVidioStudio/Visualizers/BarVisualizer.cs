using System;
using System.Windows;
using System.Windows.Media;
using TernakVidioStudio.Models;

namespace TernakVidioStudio.Visualizers
{
    /// <summary>
    /// Classic bar spectrum visualizer
    /// </summary>
    public class BarVisualizer : IVisualizer
    {
        public string Name => "Bars";
        
        private readonly bool _isHorizontal;
        
        public BarVisualizer(bool isHorizontal = false)
        {
            _isHorizontal = isHorizontal;
        }
        
        public void Render(DrawingContext context, Size canvasSize, float[] frequencyData, VisualizerPreset preset)
        {
            if (frequencyData == null || frequencyData.Length == 0)
                return;
            
            int barCount = frequencyData.Length;
            
            if (_isHorizontal)
            {
                RenderHorizontalBars(context, canvasSize, frequencyData, preset, barCount);
            }
            else
            {
                RenderVerticalBars(context, canvasSize, frequencyData, preset, barCount);
            }
        }
        
        private void RenderVerticalBars(DrawingContext context, Size canvasSize, float[] frequencyData, VisualizerPreset preset, int barCount)
        {
            double barWidth = canvasSize.Width / barCount;
            double maxHeight = canvasSize.Height * 0.8; // Leave 20% margin
            double baseY = canvasSize.Height * 0.9;
            
            for (int i = 0; i < barCount; i++)
            {
                double x = i * barWidth;
                double height = frequencyData[i] * maxHeight;
                double y = baseY - height;
                
                // Get color from scheme
                Color color = GetColorForBar(i, barCount, preset.ColorScheme);
                var brush = new SolidColorBrush(color);
                
                // Draw bar with rounded top
                var rect = new Rect(x + preset.BarSpacing / 2, y, 
                    barWidth - preset.BarSpacing, height);
                
                if (preset.RoundedCorners)
                {
                    var radius = Math.Min(barWidth / 4, 8);
                    context.DrawRoundedRectangle(brush, null, rect, radius, radius);
                }
                else
                {
                    context.DrawRectangle(brush, null, rect);
                }
                
                // Draw reflection if enabled
                if (preset.ShowReflection)
                {
                    DrawReflection(context, rect, brush, baseY);
                }
            }
        }
        
        private void RenderHorizontalBars(DrawingContext context, Size canvasSize, float[] frequencyData, VisualizerPreset preset, int barCount)
        {
            double barHeight = canvasSize.Height / barCount;
            double maxWidth = canvasSize.Width * 0.8;
            double baseX = canvasSize.Width * 0.1;
            
            for (int i = 0; i < barCount; i++)
            {
                double y = i * barHeight;
                double width = frequencyData[i] * maxWidth;
                
                // Get color from scheme
                Color color = GetColorForBar(i, barCount, preset.ColorScheme);
                var brush = new SolidColorBrush(color);
                
                // Draw bar
                var rect = new Rect(baseX, y + preset.BarSpacing / 2, 
                    width, barHeight - preset.BarSpacing);
                
                if (preset.RoundedCorners)
                {
                    var radius = Math.Min(barHeight / 4, 8);
                    context.DrawRoundedRectangle(brush, null, rect, radius, radius);
                }
                else
                {
                    context.DrawRectangle(brush, null, rect);
                }
            }
        }
        
        private void DrawReflection(DrawingContext context, Rect barRect, Brush brush, double baseY)
        {
            double reflectionHeight = barRect.Height * 0.3;
            var reflectionRect = new Rect(barRect.X, baseY, 
                barRect.Width, reflectionHeight);
            
            // Create semi-transparent brush for reflection
            var reflectionBrush = brush.Clone();
            reflectionBrush.Opacity = 0.3;
            
            context.DrawRectangle(reflectionBrush, null, reflectionRect);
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
            // HSV to RGB conversion for rainbow effect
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
            // No state to reset for bar visualizer
        }
    }
}
