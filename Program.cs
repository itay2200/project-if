using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void myFunc()
        {
            Console.WriteLine("pick a num");
            int num= int.Parse(Console.ReadLine());
            if (num % 2 == 0)
                Console.WriteLine("even");
            else
                Console.WriteLine("odd");
        }
        static void benel()
        {
            Console.WriteLine("what is the temp");
            int temp = int.Parse(Console.ReadLine());
            if (temp < 0)
                Console.WriteLine("freeze");
            else if (temp <= 30)
                Console.WriteLine("nice temp");
            else
                Console.WriteLine("very hot");
        }
        static void benal()
        {
            Console.WriteLine("put a password");
            int pwd = int.Parse(Console.ReadLine());
            if (pwd == 1234)
                Console.WriteLine("correct");
            else 
                Console.WriteLine("wrong");
        }
        static void Main(string[] args)
        {
            benal();
        }
    }
}
