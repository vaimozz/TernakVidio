namespace TernakVidioStudio.Models
{
    /// <summary>
    /// Settings for video export
    /// </summary>
    public class ExportSettings
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int FrameRate { get; set; }
        public int Bitrate { get; set; }
        public string Codec { get; set; }
        public string OutputPath { get; set; }
        
        public ExportSettings()
        {
            Width = 1920;
            Height = 1080;
            FrameRate = 60;
            Bitrate = 8000; // 8 Mbps
            Codec = "libx264";
            OutputPath = string.Empty;
        }
        
        public static ExportSettings HD720 => new ExportSettings
        {
            Width = 1280,
            Height = 720,
            FrameRate = 30,
            Bitrate = 4000
        };
        
        public static ExportSettings FullHD => new ExportSettings
        {
            Width = 1920,
            Height = 1080,
            FrameRate = 60,
            Bitrate = 8000
        };
        
        public static ExportSettings QHD => new ExportSettings
        {
            Width = 2560,
            Height = 1440,
            FrameRate = 60,
            Bitrate = 12000
        };
        
        public static ExportSettings UHD4K => new ExportSettings
        {
            Width = 3840,
            Height = 2160,
            FrameRate = 60,
            Bitrate = 20000
        };
    }
}
