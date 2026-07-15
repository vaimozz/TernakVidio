using System;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace TernakVidioStudio.Core
{
    /// <summary>
    /// Captures system audio using WASAPI Loopback
    /// </summary>
    public class AudioCapture : IDisposable
    {
        private WasapiLoopbackCapture? _capture;
        private BufferedWaveProvider? _waveProvider;
        
        public event EventHandler<float[]>? AudioDataAvailable;
        public bool IsCapturing { get; private set; }
        
        /// <summary>
        /// Start capturing system audio
        /// </summary>
        public void StartCapture()
        {
            if (IsCapturing)
                return;
            
            _capture = new WasapiLoopbackCapture();
            _waveProvider = new BufferedWaveProvider(_capture.WaveFormat)
            {
                BufferLength = 1024 * 1024, // 1MB buffer
                DiscardOnBufferOverflow = true
            };
            
            _capture.DataAvailable += OnDataAvailable;
            _capture.RecordingStopped += OnRecordingStopped;
            
            _capture.StartRecording();
            IsCapturing = true;
        }
        
        /// <summary>
        /// Stop capturing system audio
        /// </summary>
        public void StopCapture()
        {
            if (!IsCapturing)
                return;
            
            _capture?.StopRecording();
            IsCapturing = false;
        }
        
        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (_waveProvider != null && e.BytesRecorded > 0)
            {
                _waveProvider.AddSamples(e.Buffer, 0, e.BytesRecorded);
                
                // Convert bytes to float samples
                var samples = new float[e.BytesRecorded / 4]; // Assuming 32-bit float
                Buffer.BlockCopy(e.Buffer, 0, samples, 0, e.BytesRecorded);
                
                AudioDataAvailable?.Invoke(this, samples);
            }
        }
        
        private void OnRecordingStopped(object? sender, StoppedEventArgs e)
        {
            IsCapturing = false;
        }
        
        /// <summary>
        /// Get available audio capture devices
        /// </summary>
        public static MMDevice[] GetCaptureDevices()
        {
            var enumerator = new MMDeviceEnumerator();
            var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);
            
            var deviceArray = new MMDevice[devices.Count];
            for (int i = 0; i < devices.Count; i++)
            {
                deviceArray[i] = devices[i];
            }
            
            return deviceArray;
        }
        
        public void Dispose()
        {
            StopCapture();
            _capture?.Dispose();
        }
    }
}
