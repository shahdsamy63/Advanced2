using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    public interface IRepository<T> 
    {
        void print(T value);
    
    }
}
