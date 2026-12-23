using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    public class Pair<TKey,TValue>
    {
        private TKey Key { get; set; }
        private TValue Value { get; set; }
        public Pair(TKey key,TValue value)
        {
            Key = key;
            Value = value;
        }

        public void display()
        {
            Console.WriteLine($"Key : {Key} , Value : {Value} ");
        }

    }
}
