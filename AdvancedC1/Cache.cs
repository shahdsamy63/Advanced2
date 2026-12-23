using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    public class Cache<TKey,TValue>
    {
         private TValue[] cache = new TValue[4];
        public void Add(int key, TValue value)
        {
            cache[key] = value;
        }
        public TValue Get(int key)
        {
            return cache[key];
        }
        public string Remove(TValue value)
        {
            for(int i = 0; i < cache.Length; i++)
            {
                if (cache[i].Equals(value))
                {
                    cache[i] = default(TValue);
                    return "item removed";
                    break;
                }
            }
            return "item not found";
        }
        public bool Contains(TValue value)
        {
            for (int i = 0; i < cache.Length; i++)
            {
                if (cache[i].Equals(value))
                {
                    return true;
                }
            }
            return false;
        }


    }
}
