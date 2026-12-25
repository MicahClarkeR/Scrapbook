using Scrapbook.Core.Elements;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Text;
using System.Numerics;
using static Scrapbook.Core.Geometry.CanvasDefinition;

namespace Scrapbook.Core.Geometry.Utilities
{
    public static class PositionSorter
    {

        public static void Sort(uint count, SortDirection direction, uint paddingX, uint paddingY, params SizedElement[] elements)
        {
            int index = 1;
            Point2D rowDimensions = new Point2D(0, 0);
            Size biggestSize = new Size(0, 0);

            foreach(SizedElement element in elements)
            {
                Size2D size = element.Size;

                element.Position = new Point2D(rowDimensions);

                if (direction == SortDirection.Vertical)
                {
                    rowDimensions.X += size.Width + paddingX;

                    if (biggestSize.Height < size.Height)
                        biggestSize.Height = size.Height;


                    if ((index % count) == 0)
                    {
                        rowDimensions.X = 0;
                        rowDimensions.Y = biggestSize.Height + paddingY;
                    }
                }
                else
                {
                    rowDimensions.Y += size.Height + paddingY;

                    if (biggestSize.Width < size.Width)
                        biggestSize.Width = size.Width;

                    if ((index % count) == 0)
                    {
                        rowDimensions.Y = 0;
                        rowDimensions.X = biggestSize.Width + paddingX;
                    }
                }

                index++;
            }
        }
    }
}
