
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMarksn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter marks");
            int marks=int.Parse(Console.ReadLine());
            if (marks >= 90)
            {
                Console.WriteLine("Grade A+");
            }
            else if (marks >=70)
            {
                Console.WriteLine("Grade A");

            }
           else if(marks >=60)
            {
                Console.WriteLine("Grade B");

            }
            else
            {
                Console.WriteLine("Grade C or below");
            }
        }
    }
}
