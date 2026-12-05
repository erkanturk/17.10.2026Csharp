namespace _11_Methodlar_9_Recursive
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Recursive(Yinelemeli) method yapısı
             * Büyük bir yapının tamamını yapmak yerine bu işi küçük parçalara bölüp her seferinde bir kısmını
             * yapmaya yarayan yapıdır.
             * Method içerisinde koşul verilir
             * Ve koşul uyuyorsa method kendini çağırır 
             * Bu çağırma işleminde  4 defa çağıracaksa yapıyı 5 defa yapı çalışır daima 1 fazla çalışır
             * Bu yapı Lifo prensibi ile çalışır Last in first out
             */
            //Yaz();
            Console.WriteLine("Kayıt işlemleri Çoklu kayıt için 1 Tekli kayıt 2 Döngü kayıt 3");
            string islem = Console.ReadLine();
            if (islem == "1")
            {
                Console.WriteLine("Kaç değer gireceksin");
                int kayit = Convert.ToInt32(Console.ReadLine());
                CokluForm(kayit);

            }
            else if (islem == "2")
            {

                Form();
            }
            else if (islem == "3")
            {
                Console.WriteLine("Kaç değer gireceksin");
                int kayit = Convert.ToInt32(Console.ReadLine());
                Form2(kayit);
            }
        }
        //static void Yaz()//Hatalı yazım
        //{
        //    Console.WriteLine("Merhaba");
        //    Yaz();
        //}
        static void Form()
        {
            Console.WriteLine("Adınız");
            string ad = Console.ReadLine();
            Console.WriteLine("Soyad ");
            string soyad = Console.ReadLine();
            Console.WriteLine("Yaş");
            string yas = Console.ReadLine();

            Console.WriteLine($"Adınız:{ad}\nSoyadınız:{soyad}\nYaşınız:{yas}");
        }
        static void Form2(int sayi)
        {
            string ad = "";
            string soyad = "";
            string yas = "";
           
            for (int i = 0; i < sayi; i++)
            {
                Console.WriteLine("Adınız");
               ad = Console.ReadLine();
                Console.WriteLine("Soyad ");
                 soyad = Console.ReadLine();
                Console.WriteLine("Yaş");
                 yas = Console.ReadLine();
              
            }
            Console.WriteLine($"Adınız:{ad}\nSoyadınız:{soyad}\nYaşınız:{yas}");
        }
        static void CokluForm(int sayi)
        {
            Console.WriteLine("Adınız");
            string ad = Console.ReadLine();
            Console.WriteLine("Soyad ");
            string soyad = Console.ReadLine();
            Console.WriteLine("Yaş");
            string yas = Console.ReadLine();
            if (sayi > 0)
            {
                CokluForm(sayi-1);
            }
            Console.WriteLine($"Adınız:{ad}\nSoyadınız:{soyad}\nYaşınız:{yas}");
        }
    }
}
