using System.ComponentModel;

namespace AdvancedC1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Q01 >> generic class is class that use type paramter in its definition and the actual type is specified when creating an object.
                     because it allows code reusability (ex: use class with many types) and type safety (catch type errors during compilation).  */


            #region Q02
            // struct constraint we can use only value types with container classs.
            Container<int> intContainer = new();
            intContainer.Add(5);
            intContainer.Add(3);
            intContainer.Add(4);
            Console.WriteLine($"intContainer : {intContainer.Get(0)}");
            Console.WriteLine($"intContainer : {intContainer.Get(1)}");
            Console.WriteLine($"intContainer : {intContainer.Get(2)}");

            //Container<string> stringContainer = new();
            //stringContainer.Add("s");
            //stringContainer.Add("y");
            //Console.WriteLine($"stringContainer : {stringContainer.Get(0)}");
            //Console.WriteLine($"stringContainer : {stringContainer.Get(1)}");
            #endregion


            #region Q03
            //giving the type more than one type paramter.
            Pair<int, string> firstPair = new(5, "ss");
            firstPair.display();
            #endregion


            #region Q04
            //method that accept type paramters and the actual type is specified when the method is called.
            int x = 2, y = 4;
            string str1 = "str1", str2 = "str2";
            void swap<T>(ref T x, ref T y)
            {
                T temp = x;
                x = y;
                y = temp;
            }
            swap(ref x, ref y);
            swap(ref str1, ref str2);
            Console.WriteLine($"x : {x}, y : {y}");
            Console.WriteLine($"str1 : {str1}, str2 : {str2}");
            #endregion


            #region Q05
            T FindMax<T>(T[] arr) where T : IComparable
            {
                T maxValue = arr[0];
                for (int i = 0; i < arr.Length; ++i)
                {
                    if (arr[i].CompareTo(maxValue) > 0)
                        maxValue = arr[i];
                }
                return maxValue;
            }
            Console.WriteLine($"Max Value : {FindMax(new int[] { 2, 5, 3, 42 })}");
            #endregion

            #region Q06
            //generic interface it uses type paramter and classes that implement it specify the type.
            IRepository<int> repo1 = new Repo1();
            repo1.print(5);
            IRepository<string> repo2 = new Repo2();
            repo2.print("repo");
            #endregion

            #region Q07
            //T must be a struct.
            #endregion

            #region Q08,09,10,11
            //T must be a class its done by where T : class but cant do it with baseclass contraints.
            //T must have a parameterless constructor ,here cartoy has a parameterless constructor.
            //T must implement a specific interface,here cartoy implements IRepository interface
            //T or its derived types must inherit from base class, here cartoy inherits from toy.

            Box<CarToy> BoxContainer = new();
            BoxContainer.Add(new CarToy());
            Console.WriteLine($"BoxContainer : {BoxContainer.Get(0)}");
            #endregion

            //Q12 by seprating with comma and giving attention to the order (class or struct,baseclass,interface,new) ex : Box<T> where T : Toy, IRepository<T>, new().
            //Q13 it return default according to the type of type paramter value type > 0 and ref type >> null.

            #region Q14
            T SafeList<T>(T[] list, int index)
            {

                if (index < 0 || index >= list.Length) return default(T);
                else return list[index];
            }
            Console.WriteLine($"index : {SafeList<int>(new int[] { 7, 4, 2 }, 0)}");
            Console.WriteLine($"index : {SafeList<int>(new int[] { 7, 4, 2 }, 4)}");
            Console.WriteLine($"index : {SafeList<string>(new string[] { "w", "b" }, 0)}");
            Console.WriteLine($"index : {SafeList<string>(new string[] { "w", "b" }, 4)}");
            #endregion


            //Q15 covarince  lets you put list of derived types into list of base types using out keyword which makes the type paramter only used for reading and not writing.
            //Q16 contravariance it lets you put list of base types into list of derived types using in keyword which makes the type paramter only used for writing and not reading.
            //Q17 the difference is covarince is used for reading out and contravariance is used for writing in.

            //Q18 every type has its own copy which is shared between all objects of the same type.
            //Q19 by determining the type when inheriting from the generic class ex:(class Parent<T>{} ,class Child :Parent<string>).

            #region Q20
            Cache<int, string> cache = new();
            cache.Add(0, "a");
            cache.Add(1, "b");
            Console.WriteLine($"item is : {cache.Get(0)}");
            Console.WriteLine($"item is : {cache.Get(1)}");
            Console.WriteLine($"item contains : {cache.Contains("a")}");
            Console.WriteLine(cache.Remove("a"));
            #endregion
        }
    }
}
