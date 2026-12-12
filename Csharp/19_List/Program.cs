namespace _19_List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*List Generic yapıdadır en sık kullanılan koleksiyon yapısıdır.
             * Belirtilen veri tipi ile sınırsız değer tutmamızı sağlar
             * index çalışma prensibi vardır ve System.Collections.Generic catısı altındadır.
             * Arraylist'den farklı olarak sabit değerler tutabilir
             * Arraylist type safe bir yapıda değildir bu programlamada sorun yaratabilir
             * fakat list yapısı generic olduğu için zorunlu olarak typesafe yapıdadır.
             * List yapısı ile birlikte LINQ (ileri sorgulama tekniği) kullanılabilir.
             * Performans açısından Arraylist'den hızlıdır.
             * İçerisinde her veri yapısını barındırır generic kısıtlamada kullanıldığu sürece
             * <> yapısı içerisinde hangi veri tipini barındıracağını belirtiriz.
             * 
             * =>(lamda expression hızlı fonksiyon tanımlama) işareti de kullanıma uygundur.
             */
            #region List
            //List<string> adlar =new List<string>();//Boş liste
            //adlar.Add("Erkan");
            //adlar.Add("Tahsin");
            //adlar.Add("Sude");
            //adlar.Add("Altan");
            //adlar.Add("Onur");
            //adlar.Add("Furkan");
            //adlar.Add("İdil");
            //adlar.AddRange(new List<string> {"Tunahan","Uğur","Yavuz","Berkay","Yasemin",
            //    "Emir","Özge","Eda","Aleyna","Emre","Samet","Rugiya" });

            //foreach (string item in adlar)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region List2
            //List<string> ads = new List<string>()  {"Tunahan","Uğur","Yavuz","Berkay","Yasemin",
            //    "Emir","Özge","Eda","Aleyna","Emre","Samet","Rugiya" ,"Emir"};

            //List<int> yaslar = new List<int>() { 20, 30, 25, 23, 26, 27, 28, 29, 30, 29,48,31,32, 32,18 };

            // ads.ForEach(x => Console.WriteLine(x));//Foreach method döngüsü

            //Linq sorgusu ileri sorgulama yöntemi
            //yaşlar listesinden yaşı 25 den büyük kişileri liste halinde döngü ile yazdır.
            // yaslar.Where(abc => abc > 25).ToList().ForEach(x=> Console.WriteLine(x));
            //where ifadesi koşul u temsil eder içerisinde listede olması gereken koşula göre değeri aramamızı sağlar.
            //ads.Where(a => a == "Emir").ToList().ForEach(y=> Console.WriteLine(y));
            //Tolist yeni bir listeye aktararak liste halinde getirmeyi sağlar.
            //foreach (var x in ad)
            //{
            //    Console.WriteLine(x);
            //}
            //foreach (int yas in yaslar)
            //{
            //    if (yas > 25)
            //    {
            //        Console.WriteLine(yas);
            //    }
            //}
            // int bul= yaslar.Find(yas => yas == 19);
            // Console.WriteLine(bul);//eğer varsa değeri getirir yoksa 0 değeri dönderir.
            //var obj= yaslar.FirstOrDefault(yas=>yas>30);//Koşula göre tek değer döndüren yapı
            // Console.WriteLine(obj);
            //int toplam = 0;
            //for (int i = 0; i < yaslar.Count; i++)
            //{
            //    toplam += yaslar[i];
            //}
            //Console.WriteLine(toplam/yaslar.Count);
            //Console.WriteLine(toplam);

            //Console.WriteLine(yaslar.Average());
            //Console.WriteLine(yaslar.Sum());

            //yaslar.ForEach(x => Console.WriteLine(x));
            ////Console.WriteLine("**********");
            ////yaslar.OrderBy(x=>x).ToList().ForEach(x=> Console.WriteLine(x));//Küçükten büyüğe sıraladı
            ////Console.WriteLine("***********");
            ////yaslar.OrderByDescending(x=>x).ToList().ForEach(x=> Console.WriteLine(x));//Büyükten büyüğe sıraladı
            ////Console.WriteLine("*************");
            ////yaslar.Distinct().OrderBy(x => x).ToList().ForEach(x => Console.WriteLine(x));//Distinct tekilleştirme

            //Console.WriteLine("**********");
            //yaslar.Where(x=>x>25).Select(x => x * 2).ToList().ForEach(x=> Console.WriteLine(x));
            ////Select ile belirtilen koşula uyan değerleri seçip işlem yapabiliriz.
            //Console.WriteLine(yaslar.Any());//yaşlar listesi boşmu dolu mu true false döner


            #endregion
            #region List3
            int yas = 32;
            List<string> adlar = new List<string>();
            adlar.Add("Erkan 32");
            adlar.Add($"Tahsin {yas}");
            adlar.Add($"Altan {yas}");
            adlar.Add($"Onur {yas}");
            foreach (string item in adlar)
            {
                Console.WriteLine(item.GetType());
                Console.WriteLine(item);
            }


            #endregion
        }
        static int Sayilar(int s)
        {
            return s;
        }
        static int Sayilar2(int s) => s;

        static void Yaz() => Console.WriteLine("Erkan Türk");//Hızlı fonksiyon tanımlama
       

    }
}
