using System.Numerics;

namespace Scrapbook.UI.Handles.Events
{
    public class HandleFinishedMovingEventArgs : EventArgs
    {
        public readonly Vector2 TotalDistance;

        public HandleFinishedMovingEventArgs(Vector2 totalDistance)
        {
            TotalDistance = totalDistance;
        }
    }
}
