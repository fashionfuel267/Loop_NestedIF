using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Work4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Series();
        }
        //Do while
        static void Series()
        {
            int i = 1;
            do
            {
                Console.WriteLine(i);
                i++;
            } while (i>=10);

        }

    }
}
