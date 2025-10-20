using System;
using System.Collections.Generic;

namespace Marei.Collections.Tries
{
    public class Trie<TSubKey, TValue, TNode, TChildCollection> where TNode : Node<TSubKey, TValue, TChildCollection>, new() where TChildCollection : IDictionary<TSubKey, TValue>, new()
    {
        private TNode _root;

        public Trie()
        {
            _root = new TNode();
        }
    }
}
