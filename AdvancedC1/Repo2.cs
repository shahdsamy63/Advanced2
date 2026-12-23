using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    internal class Repo2: IRepository<string>
    {
        public void print(string value)
        {
            Console.WriteLine($"Generic Interface string : {value}");
        }
    }
}
