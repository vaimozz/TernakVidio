using System.Windows;

namespace TernakVidioStudio
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize FFmpeg path (will be configured later)
            // Xabe.FFmpeg.FFmpeg.SetExecutablesPath("path/to/ffmpeg");
        }
    }
}
