using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment5Oop.Models
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine(new string('-', 50));
        }

        public static void PrintSystemTitle()
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine(new string('=', 50));
        }
    }
}