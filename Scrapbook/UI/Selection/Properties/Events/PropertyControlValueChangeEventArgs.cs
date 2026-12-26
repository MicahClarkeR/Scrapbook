namespace Scrapbook.UI.Properties.Events
{
    public class PropertyControlValueChangeEventArgs : EventArgs
    {
        public readonly object OldValue, NewValue;

        public PropertyControlValueChangeEventArgs(object oldValue, object newValue)
        {
            OldValue = oldValue;
            NewValue = newValue;
        }
    }
}
