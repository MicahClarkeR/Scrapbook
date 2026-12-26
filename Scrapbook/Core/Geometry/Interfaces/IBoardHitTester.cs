using Scrapbook.Core.Documents;
using System.Numerics;

namespace Scrapbook.Core.Geometry.Interfaces
{
    public interface IBoardHitTester
    {
        Guid? HitTestPoint(BoardDocument document, Vector2 point);
        IReadOnlyList<Guid> HitTestRectangle(BoardDocument document, Rect2D rectangle, RectangleSelectionMode mode);
    }
}
