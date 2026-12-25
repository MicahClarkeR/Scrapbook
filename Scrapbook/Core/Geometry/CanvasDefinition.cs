using Scrapbook.Core.Mathematics;
using System.Numerics;
using System.Xml.Serialization;

namespace Scrapbook.Core.Geometry
{
    public sealed class CanvasDefinition
    {
        public enum SortDirection
        {
            Horizontal, Vertical
        }

        public SortDirection GetAutoSortDirection() => AutoSortDimensions.X == 0 ? SortDirection.Horizontal : SortDirection.Vertical;
        public Size2D ToSize() => new Size2D(Width, Height);
        public int Width { get; set; } = 6000;
        public int Height { get; set; } = 4000;
        public bool AutoLayoutEnabled { get; set; } = false;
        public TypeVector<uint, uint> AutoSortDimensions { get; set => CreateAutoSortDimensions(value); } = new TypeVector<uint, uint>(2, 0);
        public TypeVector<uint, uint> AutoSortMargin { get; set; } = new TypeVector<uint, uint>(4, 4);

        [XmlElement]
        public ColourValue Background { get; set; } = Colours.White;

        public CanvasDefinition()
        {

        }

        private TypeVector<uint, uint> CreateAutoSortDimensions(TypeVector<uint, uint> value)
        {
            uint x = value.X;
            uint y = value.Y;

            if (x != 0 && y != 0)
            {
                x = x < y ? 0 : x;
                y = y < x ? 0 : y;
            }

            return new TypeVector<uint, uint>(x, y);
        }
    }
}