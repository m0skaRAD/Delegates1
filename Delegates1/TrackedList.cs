using System;
using System.Collections.Generic;
using System.Text;

namespace Delegates1
{
    internal class TrackedList<T>
    {
        public delegate void CollectionChangedHandler(string action, string info);
        public event CollectionChangedHandler OnCollectionChanged;

        private List<T> _items = new List<T>();

        public int Count { get; private set;  }

        public void Add(T item)
        {
            _items.Add(item);
            OnCollectionChanged("[ADD]", $"Added item: {item}");
        }

        public bool Remove(T item)
        {
            bool removed = _items.Remove(item);
            if (removed)
            {
                OnCollectionChanged("[REMOVE]", $"Removed item: {item}");
            }
            return removed;
        }

        public void Update(int index, T newItem)
        {
            if (index < 0 || index >= _items.Count)
            {
                throw new Exception(nameof(index));
            }

            T oldItem = _items[index];
            _items[index] = newItem;
            OnCollectionChanged("[UPDATE]", $"Index {index}: '{oldItem}' changed to '{newItem}'");
        }
    }
}
