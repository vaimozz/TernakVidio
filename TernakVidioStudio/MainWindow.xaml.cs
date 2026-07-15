using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace TernakVidioStudio
{
    public partial class MainWindow : Window
    {
        private string? _currentAudioFile;
        private bool _isPlaying = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadAudioButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Audio File",
                Filter = "Audio Files|*.mp3;*.wav;*.flac;*.m4a;*.ogg|All Files|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _currentAudioFile = openFileDialog.FileName;
                AudioFileNameText.Text = System.IO.Path.GetFileName(_currentAudioFile);
                
                MessageBox.Show($"Audio file loaded: {AudioFileNameText.Text}", 
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void VisualizerType_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (VisualizerTypeCombo.SelectedItem is ComboBoxItem item)
            {
                // TODO: Switch visualizer type
                var type = item.Content.ToString();
            }
        }

        private void PlayPause_Click(object sender, RoutedEventArgs e)
        {
            _isPlaying = !_isPlaying;
            
            if (_isPlaying)
            {
                PlayPauseButton.Content = "⏸ Pause";
                // TODO: Start audio playback and visualization
            }
            else
            {
                PlayPauseButton.Content = "▶ Play";
                // TODO: Pause audio playback
            }
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            _isPlaying = false;
            PlayPauseButton.Content = "▶ Play";
            ProgressSlider.Value = 0;
            // TODO: Stop audio playback and reset
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentAudioFile))
            {
                MessageBox.Show("Please load an audio file first!", 
                    "No Audio File", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Title = "Export Video",
                Filter = "MP4 Video|*.mp4|All Files|*.*",
                DefaultExt = "mp4",
                FileName = System.IO.Path.GetFileNameWithoutExtension(_currentAudioFile) + "_visualized"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                // TODO: Export video with FFmpeg
                MessageBox.Show("Export functionality will be implemented!", 
                    "Coming Soon", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
