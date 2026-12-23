using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    public class Box<T> where T : Toy, IRepository<T>, new()
    {
        T[] box = new T[5];
        int count = 0;
        public void Add(T item)
        {
            if (count < box.Length)
            {
                box[count++] = item;
            }
        }
        public T Get(int index)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException();
            else return box[index];

        }

    }
}
