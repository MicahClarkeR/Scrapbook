using Scrapbook.Core.Properties.Interfaces;
using Scrapbook.UI.Selection.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrapbook.Core.Properties.Values
{
    public class GroupValue : PropertyValue<IDictionary<string, IProperty>>
    {
        public static GroupValue Empty => new GroupValue(new Dictionary<string, IProperty>(), null);

        private IDictionary<string, IProperty> _values = new Dictionary<string, IProperty>();

        public GroupValue(IDictionary<string, IProperty>? value = null, EventHandler<PropertyValueChangeEventArgs>? changeHandler = null) : base(value ?? new Dictionary<string, IProperty>(), changeHandler)
        {
        }

        protected override object InvokeGetValue() => _values;

        protected override void InvokeSetValue(object value)
        {
            if (value is IDictionary<string, IProperty> dictionary)
                _values = dictionary;
        }

        public int AddOrUpdate(string label, IProperty value)
        {
            if (_values.ContainsKey(label))
                _values[label] = value;
            else
                _values.Add(label, value);

            return _values.Keys.ToList().IndexOf(label);
        }

        public bool Remove(string label)
        {
            return _values.Remove(label);
        }
    }
}
