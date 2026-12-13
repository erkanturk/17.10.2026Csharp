using System;
using System.Collections.Generic;
using System.Text;

namespace _20_Class
{
    internal class Ogretmen
    {
        internal int OgretmenNo { get; set; }
        public string AdSoyad {  get; set; }
        internal protected string Brans {  get; set; }
        private int Tel { get; set; } = 0;

        public void OgretmenBilgi()
        {
            Console.WriteLine("AdSoyad"+AdSoyad);
            Console.WriteLine("Brans"+Brans);
            Console.WriteLine("Tel"+Tel);//Sınıfın içerisinde bu alanı kullandığı için dışarıya çıkarabilir private yapıyı.
            Console.WriteLine("Öğretmen No"+OgretmenNo);
        }
    }
}
