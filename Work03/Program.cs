using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Work03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("While loop");
            Series();
        }
        //while loop
        static void Series()
        {
            //while
            int i = 1;
            while (i <= 10)
            {
                Console.WriteLine(i);
                i++;
            }
        }
    }
}
