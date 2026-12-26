using Scrapbook.UI.Selection.Properties.Controls.Interaction.Args;
using Scrapbook.UI.Selection.Properties.Controls.Interfaces;

namespace Scrapbook.UI.Selection.Properties.Controls.Interaction
{
    public interface IInteractableProperty<T> : ISelectionProperties where T : InteractArgs
    {
        protected void HandleInteraction(T args);
    }
}
