using System;
using NAudio.Wave;

namespace TernakVidioStudio.Core
{
    /// <summary>
    /// Handles audio file playback using NAudio
    /// </summary>
    public class AudioPlayer : IDisposable
    {
        private IWavePlayer? _wavePlayer;
        private AudioFileReader? _audioFileReader;
        
        public event EventHandler<float[]>? AudioDataAvailable;
        public event EventHandler? PlaybackStopped;
        
        public TimeSpan CurrentTime => _audioFileReader?.CurrentTime ?? TimeSpan.Zero;
        public TimeSpan TotalTime => _audioFileReader?.TotalTime ?? TimeSpan.Zero;
        public bool IsPlaying { get; private set; }
        
        /// <summary>
        /// Load an audio file for playback
        /// </summary>
        public void Load(string filePath)
        {
            Stop();
            
            _audioFileReader = new AudioFileReader(filePath);
            _wavePlayer = new WaveOutEvent();
            
            _wavePlayer.Init(_audioFileReader);
            _wavePlayer.PlaybackStopped += OnPlaybackStopped;
        }
        
        /// <summary>
        /// Start or resume playback
        /// </summary>
        public void Play()
        {
            if (_wavePlayer != null && !IsPlaying)
            {
                _wavePlayer.Play();
                IsPlaying = true;
            }
        }
        
        /// <summary>
        /// Pause playback
        /// </summary>
        public void Pause()
        {
            if (_wavePlayer != null && IsPlaying)
            {
                _wavePlayer.Pause();
                IsPlaying = false;
            }
        }
        
        /// <summary>
        /// Stop playback and reset position
        /// </summary>
        public void Stop()
        {
            if (_wavePlayer != null)
            {
                _wavePlayer.Stop();
                IsPlaying = false;
            }
            
            if (_audioFileReader != null)
            {
                _audioFileReader.Position = 0;
            }
        }
        
        /// <summary>
        /// Seek to a specific time position
        /// </summary>
        public void Seek(TimeSpan time)
        {
            if (_audioFileReader != null)
            {
                _audioFileReader.CurrentTime = time;
            }
        }
        
        /// <summary>
        /// Get audio samples for visualization
        /// </summary>
        public float[] GetAudioSamples(int sampleCount)
        {
            if (_audioFileReader == null)
                return new float[sampleCount];
            
            var samples = new float[sampleCount];
            var position = _audioFileReader.Position;
            
            _audioFileReader.Read(samples, 0, sampleCount);
            _audioFileReader.Position = position; // Reset position for playback
            
            return samples;
        }
        
        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            IsPlaying = false;
            PlaybackStopped?.Invoke(this, EventArgs.Empty);
        }
        
        public void Dispose()
        {
            Stop();
            _wavePlayer?.Dispose();
            _audioFileReader?.Dispose();
        }
    }
}
