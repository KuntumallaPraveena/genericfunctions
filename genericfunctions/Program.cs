using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genericfunctions
{
    class myclass
    {
        internal void Display<T>(T u)
        {
            Console.WriteLine("Value of u is " + u);
        }
        internal static void Show<T>(T a,T b)
        {
            Console.WriteLine("Value of a is " + a);
            Console.WriteLine("Value of b is " + b);
        }
        internal void print<T,K>(T c,K d)
        {
            Console.WriteLine("Value of c is " + c);
            Console.WriteLine("value of d is " + d);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass m = new myclass();
            m.Display<int>(100);
            m.Display<string>("Welcome to Coders World");
            m.Display<double>(25000);
            myclass.Show<int>(300, 400);
            myclass.Show<string>("Amy", "Jackson");
            myclass.Show<bool>(true, false);
            m.print<int, string>(200, "Hello");
            m.print<int, double>(900, 45500);
        }
    }
}
