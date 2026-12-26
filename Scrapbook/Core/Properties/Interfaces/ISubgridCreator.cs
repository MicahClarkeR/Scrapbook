using Scrapbook.UI.Selection.Properties;
using Scrapbook.UI.Selection.Properties.GridRows;

namespace Scrapbook.Core.Properties.Interfaces
{
    public interface ISubgridCreator
    {
        PropertySubGrid AddSubGrid(IGridRow[]? gridRows = null, int row = 0);
    }
}
