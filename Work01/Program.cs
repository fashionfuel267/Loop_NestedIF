    
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Work01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //varaible
            Console.WriteLine("Enter first number");
            int f =int.Parse( Console.ReadLine());
            Console.WriteLine("Enter second number");
            int s = int.Parse(Console.ReadLine());
            int result = ADD(f,s);//method call/execute
            Console.WriteLine(f + "+"+s +"="+ result);//
            Console.WriteLine($"{f}+{s}= {result}");
            Console.WriteLine("Enter third number");
            int t = int.Parse(Console.ReadLine());
            result= ADD(f,s,t);
            Console.WriteLine($"{f}+{s}+{t}= {result}");
        }
        //method overloading
        static int ADD(int x, int y)
        { 
            return x+y;
        }
        static int ADD(int x, int y,int z)//parameter signature
        {
            return x + y+z;
        }


    }
}
