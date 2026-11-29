namespace _11_Methodlar_6_Params
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ödev
            /* Bir method tanımlayacağız indirim diye kullanıcıdan 2 ürün fiyatı girmesini isteyeceğiz
             * Girilen fiyatlardan ucuz olana %30 indirim uygulayacağız ve kullanıcıya 
             * 3. üründe %50 indirim olduğunu söyleyeceğiz
             * Kullanıcıdan alınan cevaba göre 3. ürünü almak isterse 3. ürünün fiyatını isteyeceğiz ve 
             * 1 2 3 ürünün fiyatlarını işlem yapılmış halinin toplamını ekrana yazdıracağız 
             * eğer 3. ürünü istemezse 1. ve 2. ürünün fiyatları görünecek.
             */
            //Indirim();
            #endregion
            #region Ödev 2
            //Rastgele 1-100 arasında değer oluşturun ve bu değerleri
            //15 değer tutan bir diziye aktaralım  ve bu dizideki tek ve çift sayıları ayrı ayrı diziye
            //Aktaran method yazılacak ve tek ve çift sayıları ayrı ayrı ekrana yazdıracak dizinin kendisinide 

            #endregion
            /*Params Methods
             * Params anahtar kelimesi ile birlikte methoda değişken sayıda aynı tipde değer vermemizi sağlayan bir yapıdır.
             * Params parametresi methodun son parametresidir 1 tane tanımlanır.
             * Params ile belirtilen parametre bir dizi olarak işlenir bu da method içinde bir dizi erişilebilecek
             * değer anlamına gelir
             * Dizi tipi ile params dizi si aynı değildir.
             */
            // Yaz(10,20,30,40);//4. parametre hata verir 3 parametre gönderilmelidir.
            //ParamsLi(10,120,11,11,22,44,66,88,77,99,66);
            //ParamsLi2();//params yapısı verilmek zorunda değildir
            //ve sınırsız sayıda değer alabilir.

            //string[] adlar = { "Erkan", "Türk", "Tahsin", "Canpolat" };
            ////Dizi("Erkan","Türk","Tahsin","Canpolat");//hata verir 4 parametre gönderdik
            //Dizi(adlar);//hata verir 4 parametre gönderdik
            //Params1("Erkan", "Türk", "Tahsin", "Canpolat", adlar[0], adlar[1], adlar[2]);
            //Params2(112,444.45,"TEst",DateTime.Now,true, false,123.45m,321.65f,'A');

            Params3("Tahsin","Canpolat");
        }
        static void Yaz(int sayi1,int sayi2,int sayi3)
        {
            Console.WriteLine(sayi1+sayi2+sayi3);
        }
        static void ParamsLi(int sayi,params int[] paramsli)
        {
            Console.WriteLine(sayi);
            foreach (int parametre in paramsli)
            {
                Console.WriteLine(parametre);
            }
        }
        static void ParamsLi2(params int[] paramsli)
        {
           
            foreach (int parametre in paramsli)
            {
                Console.WriteLine(parametre);
            }
        }
        static void Dizi(string[] dizi)
        {
            foreach (string item in dizi)
            {
                Console.WriteLine(item);
            }
        }
        static void Params1(params string[] x)
        {
            foreach (string item in x)
            {
                Console.WriteLine(item);
            }
        }
        static void Params2(params object[] x)
        {
            foreach (object item in x)
            {
                Console.WriteLine(item);
            }
        }
        static void Params3(params string[] x)
        {
            string ad = "Erkan";
            string soyad = "Türk";
            string ulke = "Türkiye";

            ad = x[0];
            soyad = x[1];
           if (x.Length >= 0 && 2<x.Length)
            {
                ulke = x[2];
            }
            Console.WriteLine($"Ad:{ad} Soyad:{soyad} Ülke:{ulke}");
        }
    }
}
