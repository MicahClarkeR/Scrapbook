using Scrapbook.Core.Properties;
using Scrapbook.UI.Selection.Properties.Controls.Interaction.Args;
using Scrapbook.UI.Selection.Properties.Controls.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrapbook.UI.Selection.Properties.Controls.Interaction
{
    public interface IInteractableProperty<T> : ISelectionProperties where T : InteractArgs
    {
        protected void HandleInteraction(T args);
    }
}
