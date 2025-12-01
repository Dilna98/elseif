using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elseif
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter an integer: ");
            int a= Convert.ToInt32(Console.ReadLine());
            //if (a % 2 == 0)
            //{
            //    Console.WriteLine("a is even");
            //}
            //else
            //{
            //    Console.WriteLine("a is odd");

            //}
            
             if(a%4==0 && a%100!=0 || a%400==0)
            {
                Console.WriteLine("a is leap", a);
            }
            else
            {
                Console.WriteLine("a is not leap");
            }
            }
        }
    }

