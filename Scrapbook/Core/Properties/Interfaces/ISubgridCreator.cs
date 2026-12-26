using Scrapbook.UI.Selection.Properties;
using Scrapbook.UI.Selection.Properties.GridRows;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrapbook.Core.Properties.Interfaces
{
    public interface ISubgridCreator
    {
        PropertySubGrid AddSubGrid(IGridRow[]? gridRows = null, int row = 0);
    }
}
