using Scrapbook.Core.Properties.Interfaces;
using Scrapbook.Core.Properties.Values;
using Scrapbook.UI.Properties;
using Scrapbook.UI.Properties.Controls.Values;
using Scrapbook.UI.Selection.Interfaces;
using Scrapbook.UI.Selection.Properties.Controls.Interfaces;
using Scrapbook.UI.Selection.Properties.GridRows;
using Scrapbook.UI.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Scrapbook.UI.Selection.Properties.Controls
{
    internal class GroupPropertyControl : PropertyControl
    {
        public string Label;

        private GroupValue _values;

        public GroupPropertyControl(string label, GroupValue? values = null)
        {
            Label = label;
            _values = values ?? GroupValue.Empty;
        }

        public int AddProperty(string label, IProperty value) => _values.AddOrUpdate(label, value);

        protected override void ConstructPropertyGrid(IPropertyGrid grid, int row = 0)
        {
            List<IGridRow> rows = new List<IGridRow>();
            string[] keys = [.. _values.Value.Keys];

            PropertySubGrid subGrid = grid.AddSubGrid([]);

            subGrid.AddRow(new LabelledRow(new()
            {
                Content = Label,
                HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch
            }));

            foreach (string key in keys)
            {
                IProperty found = _values.Value[key];
                ISelectionProperties? created = PropertyControlCreationService.GetControl(found, key);

                if (created != null)
                {
                    created.GetProperties(subGrid, row);
                }
            }

            /*PropertySubGrid subGrid = grid.AddSubGrid
            (
                [
                    new LabelledRow(new()
                    {
                        Content = Label,
                        HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center,
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch
                    }),
                    new LabelledElementRow("X", _xBox = new TextBox()
                    {
                        Text = Value.X.ToString(),
                    }),
                    new LabelledElementRow("Y", _yBox = new TextBox()
                    {
                        Text = Value.Y.ToString(),
                    })
                ]
            );

            _xListener = new TextBoxFocusListener(_xBox);
            _xListener.TextBoxFocusValueChange += (s, e) => UpdateX();
            _yListener = new TextBoxFocusListener(_yBox);
            _yListener.TextBoxFocusValueChange += (s, e) => UpdateY();*/
        }
    }
}
