using Scrapbook.Core.Properties.Values;
using Scrapbook.UI.Selection.Properties.Controls.Interfaces;

namespace Scrapbook.UI.Properties.Controls.Values
{
    public sealed class StringPropertyControl : SimplePropertyControl<StringValue>, ISelectionProperties
    {
        public StringPropertyControl(string label, StringValue value) : base(label, value)
        {
        }

        protected override StringValue? ValueTypeFromString(string value) => new StringValue(value);
    }
}
