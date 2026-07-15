namespace TernakVidioStudio.Core
{
    /// <summary>
    /// Represents a frequency band with its amplitude value
    /// </summary>
    public class FrequencyBand
    {
        public float Frequency { get; set; }
        public float Amplitude { get; set; }
        public float SmoothedAmplitude { get; set; }
        public int BandIndex { get; set; }
        
        public FrequencyBand(int bandIndex, float frequency)
        {
            BandIndex = bandIndex;
            Frequency = frequency;
            Amplitude = 0f;
            SmoothedAmplitude = 0f;
        }
        
        /// <summary>
        /// Apply smoothing to amplitude changes
        /// </summary>
        public void ApplySmoothing(float smoothingFactor)
        {
            SmoothedAmplitude = SmoothedAmplitude * smoothingFactor + Amplitude * (1f - smoothingFactor);
        }
    }
}
