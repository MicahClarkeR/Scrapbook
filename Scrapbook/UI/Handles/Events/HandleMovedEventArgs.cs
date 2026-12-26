using System.Numerics;

namespace Scrapbook.UI.Handles.Events
{
    public class HandleMovedEventArgs : EventArgs
    {
        public readonly Vector2 Distance;

        public HandleMovedEventArgs(Vector2 distance)
        {
            Distance = distance;
        }
    }
}
