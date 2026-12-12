namespace _19_List_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kisi kisi = new Kisi();
            kisi.Ad = "Erkan";
            kisi.Soyad = "Türk";
            kisi.Yas = 32;
            kisi.Cinsiyet = 'E';
            kisi.Boy = 1.78;
            Kisi kisi2 = new Kisi();
            kisi2.Ad = "Tahsin";
            kisi2.Soyad = "Canpolat";
            kisi2.Yas = 35;
            kisi2.Cinsiyet = 'E';
            kisi2.Boy = 1.90;
            Kisi kisi3 = new Kisi();
            kisi3.Ad = "Altan Emre";
            kisi3.Soyad = "Demirci";
            kisi3.Yas = 36;
            kisi3.Cinsiyet = 'E';
            kisi3.Boy = 1.90;
            Kisi kisi4 = new Kisi();
            kisi4.Ad = "Onur";
            kisi4.Soyad = "Yağız";
            kisi4.Yas = 33;
            kisi4.Cinsiyet = 'E';
            kisi4.Boy = 1.90;
            Console.WriteLine(kisi.Ad+" "+kisi.Soyad+" "+kisi.Yas+" "+kisi.Boy+" "+kisi.Cinsiyet);
            //List<string> list = new List<string>();
            //list.Add(kisi.Ad);
            //list.Add(kisi.Soyad);
            //list.Add(kisi2.Ad);
            //list.Add(kisi2.Soyad);
            //list.Add(kisi3.Ad);
            //list.Add(kisi3.Soyad);
            //list.Add(kisi4.Ad);
            //list.Add(kisi4.Soyad);
            //foreach (string k in list)
            //{
            //    Console.WriteLine(k);
            //}
            List<Kisi> kisiListesi = new List<Kisi>();
            kisiListesi.Add(kisi);//Ad soyad cinsiyet yaş  boy tüm değerleri ekle
            kisiListesi.Add(kisi2);
            kisiListesi.Add(kisi3);
            kisiListesi.Add(kisi4);
            foreach (var item in kisiListesi)
            {
                Console.WriteLine(item.Ad + " " + item.Soyad + " " + item.Yas + " " + item.Boy + " " + item.Cinsiyet);
            }
            Console.WriteLine("*****************");
            foreach (Kisi kisis in kisiListesi)
            {
                Console.WriteLine(kisis.Ad + " " + kisis.Soyad + " " + kisis.Yas.GetType() + " " + kisis.Boy + " " + kisis.Cinsiyet);
            }
           var lists= kisiListesi.Where(x => x.Yas > 25).ToList();
            foreach (var item in lists)
            {
                Console.WriteLine(item.Yas);
            }

            Console.WriteLine("Aranacak değer");
            string deger = Console.ReadLine();
          var c=  kisiListesi.FirstOrDefault(x => x.Soyad == deger);
            Console.WriteLine(c.Ad+" "+c.Soyad+" "+c.Yas);
        }
    }
    class Kisi
    {
        public string Ad;
        public string Soyad;
        public int Yas;
        public char Cinsiyet;
        public double Boy;
    }
}
