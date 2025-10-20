using System;
using System.Collections.Generic;

namespace Marei.Collections.Tries
{
    public class Node<TSubKey, TValue, TChildCollection> where TChildCollection : IDictionary<TSubKey, TValue>, new()
    {
        private TSubKey _subKey;
        private TValue _value;
        private TChildCollection _children;
        private bool _hasValue;

        public TSubKey SubKey => _subKey;
        public TValue Value => _value;
        public TChildCollection Children => _children;
        public bool HasValue => _hasValue;

        public Node()
        {
            _subKey = default!;
            _value = default!;
            _children = new TChildCollection();
            _hasValue = false;
        }

        public Node(TSubKey subKey, TValue value, bool hasValue)
        {
            _subKey = subKey;
            _value = value;
            _children = new TChildCollection();
            _hasValue = hasValue;
        }

        public void SetHasValue(TValue value)
        {
            _value = value;
            _hasValue = true;
        }

        public void RemoveHasValue()
        {
            _value = default!;
            _hasValue = false;
        }
    }
}
