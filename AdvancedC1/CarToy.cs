using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC1
{
    public class CarToy:Toy, IRepository<CarToy>
    {
        public CarToy()
        {
            Console.WriteLine("This is CarToy");
        }

        public void print(CarToy value)
        {
            Console.WriteLine("This is CarToy repo");

        }
    }
}
