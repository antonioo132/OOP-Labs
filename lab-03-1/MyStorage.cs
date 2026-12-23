using System;
using System.Collections.Generic;
using System.Text;

namespace laba3_1_oop
{
    public class MyStorage<T>
    {
        private List<T> Items = new List<T>();
        private int currentIndex = 0;
        public void add(T item)
        {
            Items.Add(item);
        }
        public bool eol()
        {
            return currentIndex >= Items.Count;
        }
        public void first()
        {
            currentIndex = 0;
        }
        public void next()
        {
            if (!eol())
            {
                currentIndex++;
            }
        }
        public T getObject()
        {
            if (!eol())
            {
                return Items[currentIndex];
            }
            return default;
        }
        public void removeCurrent()
        {
            if (!eol())
            {
                Items.RemoveAt(currentIndex);
            }
        }
        public int Getcount()
        {
            return Items.Count;
        }
    }
}
