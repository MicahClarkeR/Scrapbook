using System.Windows;

namespace Scrapbook.UI.Selection.Properties.Controls.Interaction.Args
{
    public class ButtonClickArgs : InteractArgs
    {
        public readonly RoutedEventArgs MouseButtonArgs;

        public ButtonClickArgs(RoutedEventArgs args)
        {
            MouseButtonArgs = args;
        }
    }
}
