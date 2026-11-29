namespace _11_Methodlar_5_Optional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Optional Parameters
             * Normal method yapısında bir parametre varsa bu parametre değeri verilmesi zorunludur
             * Fakat bu parametre değerinin verilmeme  durumu olması için isteğe bağlı parametre tanımlanması gerekir.
             * 
             * Örneğin bir sitede cinsiyet değeri belirtmek istemiyoruz ama bu değerin alınması lazım null kalamaz
             * sizin belirtmek istemediğiniz durumda site veri tabanında yine değer olacak fakat null olarak değer gitmeyecek
             * ama siz bu değeri göndermeden işlem yapmanız gerekecek
             * bu doğrultuda parametre değeri varsayılan değeri alır 
             * isteğe bağlı parametre yapısı kullanılmalıdır bu alanda
             * isteğe bağlı parametreler daima son parametrelerdir zorunlu parametrenin önünde tanımlanamaz
             * istediğimiz miktarda isteğe bağlı parametre tanımlayabiliriz.
             */
            #region Örnek1
            //Yaz("Test","test2");//zorunlu parametre değerleri mutlaka verilmelidir.

            //UrunKaydet("klavye","logitech",20);//Değer göndermezsek varsayılanı çalıştırır.
            //UrunKaydet("mouse","logitech",20,"bilgisayar bileşenleri");//Eğer değer gönderirsek gönderileni alır
            #endregion
            DateTime time = Convert.ToDateTime("2001-01-01");
            Personel("Yasemin Bulut",25,time);
            Personel("Erkan Türk",32,time,"Yazılım","İspanya","Erkek");

            Console.WriteLine("Adınız soyadınız");
            string adSoy= Console.ReadLine();
            Personel(adSoyad: adSoy, yas:23,dogumTarihi:time,meslek:"Junior Dev",cinsiyet:"Erkek");
            Console.WriteLine(value:"Test");
        }
        #region Örnek1
        //static void Yaz(string metin , string deger)
        //{
        //    Console.WriteLine($"{metin} {deger}");
        //}
        //static void UrunKaydet(string urunAdi ,string marka,int stok,string kategori="Elektronik")//son parametre isteğe bağlı
        //{
        //    Console.WriteLine($"ürün adı:{ urunAdi} marka:{marka} stok:{stok} kategori:{kategori}");
        //}
        #endregion
        static void Personel(string adSoyad,int yas,DateTime dogumTarihi,
            string meslek="Serbest meslek",string ulke="Türkiye",string cinsiyet="Belirtmek istemiyor")
        {
            Console.WriteLine($"Ad Soyad:{adSoyad} Yaş:{yas} DogumTarihi:{dogumTarihi} " +
                $"Meslek:{meslek} Ülke:{ulke} Cinsiyet:{cinsiyet}");
        }
    }
}
