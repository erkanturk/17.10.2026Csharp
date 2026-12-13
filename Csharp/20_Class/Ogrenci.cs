using System;
using System.Collections.Generic;
using System.Text;

namespace _20_Class
{
    internal class Ogrenci
    {
        //Private olan değeri varsayılan olarak 0 değerini vereceğiz 0 değerini gösterecek fakat dışarıda kullanılamayacak
        private int OgrenciNo { get; set; } = 0;
        //Get veri getirmek okumak  Set var olan değeri güncellemek yada olmayan değeri eklemek.
        //init yapısı ise değer tanımlanırken okuma amaçlı verilen ilk yapıdır değiştirilmez.
        private string AdSoyad { get; set; } = string.Empty;//Boş değere izin verir.
        private string? Bolum { get; set; }//? Allow Null boş bırakmaya izin ver

        private void Test()
        {
            AdSoyad = "Erkan Türk";
            Bolum = "Yazilim";
            Console.WriteLine("Ad"+AdSoyad);
            Console.WriteLine("Bolum"+Bolum);
            Console.WriteLine("Ogrenci No"+OgrenciNo);
           
        }
    }
}
