using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lecture_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i=1; i<=4; i++)
            {
                for (int j=1; j<=i; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            int rows = 4;
            int num = 1;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(num + " ");
                    num += 2;
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            int count = 1;
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(count + " ");
                    count ++;
                }
                Console.WriteLine();
            }
            Console.WriteLine();





            for (int i = 1; i <= 4; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write((2*j-1) + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            for (int i=1; i<=5; i++)
            {
                for(int j=1; j<= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            for (int i = 10; i >= 1; i--)
            {
                for (int j = 10; j >= 1; j--)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
