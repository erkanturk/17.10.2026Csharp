using System;
using System.Collections.Generic;
using System.Text;

namespace _20_Class_3_Static_NonStatic
{
    internal class Araba//nonstatic
    {
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string UretimYili { get; set; }

        public void Kaydet()
        {
            List<Araba> arabas = new List<Araba>();
            Console.WriteLine("Marka");
            Marka = Console.ReadLine();
            Console.WriteLine("Model");
            Model = Console.ReadLine();
            Console.WriteLine("Üretim Yılı");
            UretimYili = Console.ReadLine();
            Console.WriteLine($"Marka:{Marka} Model:{Model} Üretim Yılı:{UretimYili}");

            arabas.Add(this);//this o anki sınıfın nesnelerini temsil eder.
            for (int i = 0; i < arabas.Count; i++)
            {
                Console.WriteLine(arabas[i].Marka + " " + arabas[i].Model + " " + arabas[i].UretimYili);
            }
        }
        public void Kaydet2()
        {
            List<Araba> arabas = new List<Araba>();
            Araba araba = new Araba();
            Console.WriteLine("Marka");
            araba.Marka = Console.ReadLine();
            Console.WriteLine("Model");
            araba.Model = Console.ReadLine();
            Console.WriteLine("Üretim Yılı");
            araba.UretimYili = Console.ReadLine();
            Console.WriteLine($"Marka:{Marka} Model:{Model} Üretim Yılı:{UretimYili}");

            arabas.Add(araba);//this o anki sınıfın nesnelerini temsil eder.
            for (int i = 0; i < arabas.Count; i++)
            {
                Console.WriteLine(arabas[i].Marka+" "+ arabas[i].Model+" "+ arabas[i].UretimYili);
            }
        }


    }
}
