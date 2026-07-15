using System.Windows;

namespace TernakVidioStudio.Models
{
    public enum LogoPosition
    {
        TopLeft,
        TopCenter,
        TopRight,
        MiddleLeft,
        MiddleCenter,
        MiddleRight,
        BottomLeft,
        BottomCenter,
        BottomRight,
        Custom
    }
    
    /// <summary>
    /// Settings for logo overlay and effects
    /// </summary>
    public class LogoSettings
    {
        public string? LogoPath { get; set; }
        public LogoPosition Position { get; set; }
        public Point CustomPosition { get; set; }
        public double Scale { get; set; }
        public double Opacity { get; set; }
        public bool EnableSpectrumEffect { get; set; }
        public bool EnablePulse { get; set; }
        public double PulseIntensity { get; set; }
        
        public LogoSettings()
        {
            LogoPath = null;
            Position = LogoPosition.BottomRight;
            CustomPosition = new Point(0, 0);
            Scale = 1.0;
            Opacity = 1.0;
            EnableSpectrumEffect = false;
            EnablePulse = false;
            PulseIntensity = 0.5;
        }
        
        public Point GetPosition(Size canvasSize, Size logoSize)
        {
            if (Position == LogoPosition.Custom)
                return CustomPosition;
            
            double margin = 20;
            
            return Position switch
            {
                LogoPosition.TopLeft => new Point(margin, margin),
                LogoPosition.TopCenter => new Point((canvasSize.Width - logoSize.Width) / 2, margin),
                LogoPosition.TopRight => new Point(canvasSize.Width - logoSize.Width - margin, margin),
                LogoPosition.MiddleLeft => new Point(margin, (canvasSize.Height - logoSize.Height) / 2),
                LogoPosition.MiddleCenter => new Point((canvasSize.Width - logoSize.Width) / 2, (canvasSize.Height - logoSize.Height) / 2),
                LogoPosition.MiddleRight => new Point(canvasSize.Width - logoSize.Width - margin, (canvasSize.Height - logoSize.Height) / 2),
                LogoPosition.BottomLeft => new Point(margin, canvasSize.Height - logoSize.Height - margin),
                LogoPosition.BottomCenter => new Point((canvasSize.Width - logoSize.Width) / 2, canvasSize.Height - logoSize.Height - margin),
                LogoPosition.BottomRight => new Point(canvasSize.Width - logoSize.Width - margin, canvasSize.Height - logoSize.Height - margin),
                _ => new Point(margin, margin)
            };
        }
    }
}
