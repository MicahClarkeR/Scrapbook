using Scrapbook.UI.Selection.Interfaces;

namespace Scrapbook.UI.Selection.Properties.Controls.Interfaces
{
    public interface ISelectionProperties
    {
        public void GetProperties(IPropertyGrid grid, int row = 0);
    }
}
