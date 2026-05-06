using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Work6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int saleAmount = 0;
            Console.WriteLine("Enter sales amount");
            saleAmount= int.Parse(Console.ReadLine());  
            if(saleAmount>4000)
            {
                double amount = saleAmount * 0.05 ;
                Console.WriteLine($"Commision Amount 5% & amount= {amount}");
            }
            else if(saleAmount>3000)
            {
                Console.WriteLine("Commision Amount 4%");

            }
            else if (saleAmount > 2000)
            {
                Console.WriteLine("Commision Amount 3%");

            }
            else if (saleAmount > 1000)
            {
                Console.WriteLine("Commision Amount 2%");

            }
            else
            {
                Console.WriteLine("Commission mount 1%");
            }
        }
    }
}
