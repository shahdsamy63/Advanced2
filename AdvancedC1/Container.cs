using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AdvancedC1
{
    public class Container<T> where T:struct
    {
        T[] container = new T[5];
        int count = 0;
        public void Add(T item)
        {
                if (count <container.Length)
                {
                    container[count++] = item;
                }
        }
        public T Get(int index)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException();
            else return container[index];
           
        }




    }
}