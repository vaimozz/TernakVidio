using System;
using System.Linq;
using MathNet.Numerics;
using MathNet.Numerics.IntegralTransforms;

namespace TernakVidioStudio.Core
{
    /// <summary>
    /// Performs FFT analysis on audio data to extract frequency information
    /// </summary>
    public class AudioAnalyzer
    {
        private readonly int _fftSize;
        private readonly int _sampleRate;
        private readonly FrequencyBand[] _frequencyBands;
        
        public FrequencyBand[] FrequencyBands => _frequencyBands;
        
        public AudioAnalyzer(int bandCount = 64, int fftSize = 4096, int sampleRate = 44100)
        {
            _fftSize = fftSize;
            _sampleRate = sampleRate;
            _frequencyBands = new FrequencyBand[bandCount];
            
            InitializeFrequencyBands();
        }
        
        private void InitializeFrequencyBands()
        {
            // Create logarithmic frequency bands (more detail in bass, less in treble)
            for (int i = 0; i < _frequencyBands.Length; i++)
            {
                float frequency = GetFrequencyForBand(i);
                _frequencyBands[i] = new FrequencyBand(i, frequency);
            }
        }
        
        private float GetFrequencyForBand(int bandIndex)
        {
            // Logarithmic scale from 20Hz to 20kHz
            float minFreq = 20f;
            float maxFreq = 20000f;
            float logMin = (float)Math.Log10(minFreq);
            float logMax = (float)Math.Log10(maxFreq);
            float logRange = logMax - logMin;
            
            float normalizedIndex = (float)bandIndex / _frequencyBands.Length;
            float logFreq = logMin + normalizedIndex * logRange;
            
            return (float)Math.Pow(10, logFreq);
        }
        
        /// <summary>
        /// Analyze audio samples and update frequency bands
        /// </summary>
        public void Analyze(float[] samples, float sensitivity = 1.0f, float smoothing = 0.5f)
        {
            if (samples.Length < _fftSize)
            {
                Array.Resize(ref samples, _fftSize);
            }
            
            // Apply Hamming window to reduce spectral leakage
            var windowedSamples = ApplyHammingWindow(samples);
            
            // Convert to complex numbers for FFT
            var complexSamples = windowedSamples.Select(s => new Complex32(s, 0)).ToArray();
            
            // Perform FFT
            Fourier.Forward(complexSamples, FourierOptions.Bakward);
            
            // Calculate magnitude spectrum
            var magnitudes = complexSamples.Select(c => c.Magnitude).ToArray();
            
            // Update frequency bands
            UpdateFrequencyBands(magnitudes, sensitivity, smoothing);
        }
        
        private float[] ApplyHammingWindow(float[] samples)
        {
            var windowed = new float[samples.Length];
            for (int i = 0; i < samples.Length; i++)
            {
                float window = 0.54f - 0.46f * (float)Math.Cos(2 * Math.PI * i / (samples.Length - 1));
                windowed[i] = samples[i] * window;
            }
            return windowed;
        }
        
        private void UpdateFrequencyBands(float[] magnitudes, float sensitivity, float smoothing)
        {
            int bandsPerFrequency = _fftSize / 2 / _frequencyBands.Length;
            
            for (int i = 0; i < _frequencyBands.Length; i++)
            {
                int startBin = i * bandsPerFrequency;
                int endBin = Math.Min(startBin + bandsPerFrequency, magnitudes.Length);
                
                // Calculate average magnitude for this band
                float sum = 0;
                for (int bin = startBin; bin < endBin; bin++)
                {
                    sum += magnitudes[bin];
                }
                
                float average = sum / bandsPerFrequency;
                
                // Apply sensitivity and normalize
                _frequencyBands[i].Amplitude = Math.Min(average * sensitivity, 1.0f);
                
                // Apply smoothing
                _frequencyBands[i].ApplySmoothing(smoothing);
            }
        }
        
        /// <summary>
        /// Get the frequency bin for a specific frequency
        /// </summary>
        public int GetBinForFrequency(float frequency)
        {
            return (int)(frequency / (_sampleRate / 2f) * (_fftSize / 2));
        }
        
        /// <summary>
        /// Get normalized amplitude for visualization (0-1 range)
        /// </summary>
        public float[] GetNormalizedAmplitudes(bool useSmoothed = true)
        {
            return _frequencyBands.Select(b => 
                useSmoothed ? b.SmoothedAmplitude : b.Amplitude
            ).ToArray();
        }
    }
}
