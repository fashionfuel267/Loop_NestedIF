using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Work5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string answer = "";
            do
            {
                Console.WriteLine("enter number");
                int n =int.Parse(  Console.ReadLine());
                if(n%2==0)
                {
                    Console.WriteLine($"{n} is even.");
                }
                else
                {
                    Console.WriteLine($"{n} is odd.");
                }
                Console.WriteLine("Do you want to continue[y/n]");
                answer= Console.ReadLine();
            } while (answer.ToLower()=="y");

        }

    }
}
