using Scrapbook.Core.Properties.Interfaces;
using Scrapbook.UI.Selection.Properties.Events;
using System.Windows;
using System.Windows.Controls;

namespace Scrapbook.UI.Selection.Interfaces
{
    public interface IPropertyGrid : ISubgridCreator
    {
        public event EventHandler<PropertyRowAddedEventArgs>? OnRowAdded;
        public void Initalise();
        public void AddRow(UIElement content);
        public void AddRow(string label, UIElement element);
        public void AddRow(Label label, UIElement element);
        public void Clear();
    }
}
