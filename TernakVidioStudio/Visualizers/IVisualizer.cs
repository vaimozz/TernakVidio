using System.Windows;
using System.Windows.Media;
using TernakVidioStudio.Models;

namespace TernakVidioStudio.Visualizers
{
    /// <summary>
    /// Interface for all visualizer types
    /// </summary>
    public interface IVisualizer
    {
        /// <summary>
        /// Render the visualization with frequency data
        /// </summary>
        void Render(DrawingContext context, Size canvasSize, float[] frequencyData, VisualizerPreset preset);
        
        /// <summary>
        /// Reset visualizer state
        /// </summary>
        void Reset();
        
        /// <summary>
        /// Get the name of this visualizer
        /// </summary>
        string Name { get; }
    }
}
