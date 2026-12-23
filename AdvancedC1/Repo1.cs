using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    internal class Repo1 : IRepository<int>
    {
        public void print(int value)
        {
            Console.WriteLine($"Generic Interface int : {value}");
        }
    }
}
