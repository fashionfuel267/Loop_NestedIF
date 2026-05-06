using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Work_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter number");
            int n =int.Parse( Console.ReadLine());
            Console.WriteLine(Sum(n));
            Console.WriteLine(Sum());
        }
        //loop
        static int Sum(int n)
        {
            int sum = 0;
            for(int i = 1; i <= n; i++)
            {
                //sum= sum+i;
                sum += i;
            }
            return sum;
        }
        static int Sum()
        {
            int sum = 0;
            for (int i = 1; i <= 100; i++)
            {
                //sum= sum+i;
                sum += i;
            }
            return sum;
        }
    }
}
