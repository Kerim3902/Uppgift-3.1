using System;
using System.ComponentModel.Design;
namespace Uppgift3_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur gammal är du");
            int ålder = int.Parse(Console.ReadLine());
            if (ålder > 16 && ålder < 20)
            {
                Console.WriteLine("Du får delta med i tävlingen");
            }
            else
            {
                Console.WriteLine("Tyvärr, du får inte delta i tävlingen");
            }

        }
    }
}

﻿
 


