using System;
using UnityEngine;

namespace Code.CoreSystem
{
    [Serializable]
    public class NotifyValue<T>
    {
        [SerializeField] private T _value;
        public delegate void ChangedValue(T prev, T next);
        public event ChangedValue OnValueChanged;
        
        public T Value
        {
            get => _value;
            set
            {
                T before = _value;
                _value = value;
                if ((before == null && value != null) || !before.Equals(_value))
                {
                    OnValueChanged?.Invoke(before, _value);
                }
            }
        }
        public NotifyValue(T value)
        {
            _value = value;
        }
        public NotifyValue()
        {
            _value = default(T);
        }
    }
}