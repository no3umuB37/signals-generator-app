using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScottPlot;
using ScottPlot.Plottable;
using SignalProcessing.Core;

namespace SignalGenerator.App
{
    public sealed class SignalMarkerRenderer
    {
        private readonly Plot _plot;
        private readonly List<IPlottable> _markers = new List<IPlottable>();

        public SignalMarkerRenderer(Plot plot)
        {
            if (plot == null)
                throw new ArgumentNullException(nameof(plot));

            _plot = plot;
        }

        public void AddMarker(float time, float value, CrossingDirection direction)
        {
            Color color;
            if (direction == CrossingDirection.Up)
                color = Color.Green;
            else
                color = Color.Red;

            MarkerPlot marker = _plot.AddMarker(time, value, MarkerShape.filledCircle, 9, color);
            _markers.Add(marker);
        }

        public void ClearMarkers()
        {
            foreach (IPlottable marker in _markers)
                _plot.Remove(marker);
            _markers.Clear();
        }
    }
}
