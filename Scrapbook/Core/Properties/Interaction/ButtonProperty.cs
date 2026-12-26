using Scrapbook.Core.Properties.Interfaces;
using Scrapbook.UI.Selection.Properties.Controls.Interaction.Args;

namespace Scrapbook.Core.Properties.Interaction
{
    public class ButtonProperty : IProperty
    {
        public EventHandler<ButtonClickArgs>? OnClick;
        public readonly string Label;

        public ButtonProperty(string label, EventHandler<ButtonClickArgs>? onClick = null) : base()
        {
            Label = label;

            if (onClick != null)
                OnClick += onClick;
        }
    }
}
