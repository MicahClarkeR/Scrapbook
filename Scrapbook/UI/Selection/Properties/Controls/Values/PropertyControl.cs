using Scrapbook.UI.Properties.Events;
using Scrapbook.UI.Selection.Interfaces;
using Scrapbook.UI.Selection.Properties.Controls.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Scrapbook.UI.Properties.Controls.Values
{

    public abstract class PropertyControl : Control, ISelectionProperties
    {
        
        public void GetProperties(IPropertyGrid masterGrid, int row = 0)
        {
            IPropertyGrid mainGrid = masterGrid.AddSubGrid();
            ConstructPropertyGrid(mainGrid, 0);


        }

        protected abstract void ConstructPropertyGrid(IPropertyGrid grid, int row = 0);
        public event EventHandler<PropertyControlValueChangeEventArgs>? PropertyChanged;

        protected void RaisePropertyChanged(PropertyControlValueChangeEventArgs e) => PropertyChanged?.Invoke(this, e);
    }
}
