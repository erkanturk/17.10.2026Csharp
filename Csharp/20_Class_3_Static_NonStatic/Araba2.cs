using System;
using System.Collections.Generic;
using System.Text;

namespace _20_Class_3_Static_NonStatic
{
    internal static class Araba2
    {
        public const string Marka = "Audi";
        public static string Model = "A4";
        public static string UretimYili { get; set; }
      
        public static void Kaydet()
        {
            Console.WriteLine("Model");
            Model = Console.ReadLine();
            Console.WriteLine("Üretim Yılı");
            UretimYili = Console.ReadLine();
            Console.WriteLine($"Marka:{Marka} Model:{Model} Üretim Yılı:{UretimYili}");
        }
        static Araba2()
        {
            
        }


    }
}
