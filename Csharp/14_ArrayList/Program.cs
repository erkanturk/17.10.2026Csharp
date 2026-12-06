using System.Collections;

namespace _14_ArrayList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ManavOtomasyonu
            /*
            HAL - Toptancı
           * Manava ürün almaya geliyor. Manava "Meyve mi Sebze mi?"
           * 5 adet meyve listelenecek
           * Meyve seçildikten sonra "Kaç Kilo?"
           * Meyve satıldıktan sonra "Başka bir arzunuz var mı?" 
           * Evet derse tekrar "Meyve mi Sebze mi?" satırına döndüreceğiz
           * Hayır. "iyi günler" diyerek manav kısmına geçeceğiz
           * 
           * 
            MANAV
           * "Meyve mi Sebze mi?" diye müşteriye soracağız.
           * Halden almış olduğumuz meyve veya sebzeleri listeleyeceğiz.
           * Müşteri ürün seçtikten sonra "Kaç Kilo?" sorusunu sorun
           * Girilen kilo bilgisini manavın halden aldığı kilo ile kıyaslayarak ürün satınız.
           * Elde olan ürün var olan kilosu kadar satılırsa, manavın ürünlerinden silin.
           * Ürün satıldıktan sonra "Başka bir arzunuz var mı?"
           * Evet derse tekrar "Meyve mi Sebze mi?" satırına döndüreceğiz
           * Hayır derse "Afiyet olsun" Müşteri kısmına geçiniz

           MÜŞTERİ
           * Alınan ürünleri ekrana yazdırınız.
            */
            #endregion

            /*ArrayList
             * Dizilere benzer olarak içerisinde birden fazla değeri barındıran data yapısıdır.
             * int[] string[] char[] gibi arrayler sadece ilgili data tiplerini tutabilirken
             * Collections yapıları daha karmaşık yapılarıda beraberinde içerisinde tutabilir.
             * Dizilerden farklı olarak bir veri tipi belirtmemize gerek kalmaz ve maksimum uzunluğu
             * 2 üzeri n olarak artar  System.Collections yapısını kullanırlar ve ICollection ve IEnumarable yapısını implemente 
             * etmişlerdir 
             * Koleksiyon yapıları => ArrayList,Stack,Queue ,SortedList,HashTable,List(Generic)
             * Arraylist her değeri object olarak tutar bu yüzden çalışma prensibi boxing unboxingdir
             * Arraylist Generic bir yapıda değildir
             */
            #region Boş Arraylist
            //ArrayList arrayList = new ArrayList();//Örneklem Nesneleme instance
            //arrayList.Add("Erkan");
            //arrayList.Add("Türk");
            //arrayList.Add(32);
            //arrayList.Add('E');
            //arrayList.Add(true);
            //arrayList.Add(DateTime.Now);
            //arrayList.Add(DateTime.Now);
            //arrayList.Add(DateTime.Now);
            //arrayList.Add(DateTime.Now);
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item.GetType());
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine(arrayList.Count);
            //Console.WriteLine(arrayList.Capacity);

            #endregion
            #region Dolu Arraylist
            //ArrayList list = new ArrayList() { "Erkan", "Türk", 'A', 'B', 'C', 123, 432.5, true };
            //list.Add("test");
            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}
            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);//index kullanarak çalışırlar.
            //}

            #endregion


            #region ArrayList Methodları
            ArrayList list = new ArrayList();
            #region Ekleme&&Silme
            //list.Add(1);//Tekli ekleme
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);
            //list.AddRange(new ArrayList { "Erkan", "Aleyna", "Tunahan", "Yasemin", "Emir", "Sude", "Eda", "Özge", "Samet", "Rugiya" });
            //Dizi(list);
            ////list.Clear();//Diziyi tamamen temizler
            ////list.Remove("Erkan");//remove değeri valueya göre siler
            ////list.RemoveAt(3);//index değerine göre siler
            //list.RemoveRange(3,5);//3. index dahil 5 eleman sil belli aralığı siler
            //Dizi(list);
            #endregion
            #region Ekleme
            //list.Insert(0,"Tahsin");//ilk değer index ikinci değer value istediğimiz alana ekleme yapar.
            //string[] adlar = { "Altan", "Onur", "Furkan", "Süleyman" };
            //list.InsertRange(2, adlar);//ilk değer index ve eklenecek valuelar.
            //Dizi(list);

            #endregion
            #region Reverse&&Sort
            //list.Reverse();
            //list.Sort();//Metinsel veya tamamen sayısal olmalıdır.
            // ArrayList sayiList = new ArrayList() { 101, 202, 320, 140, 150, 60, 10 };
            //// sayiList.Sort();
            //// sayiList.Reverse();
            // //list.Reverse();
            // Dizi(sayiList);
            // Dizi(list);
            #endregion
            #region Indexof&&LastIndexof
            //list.AddRange(new ArrayList { "Amasya", "İzmir", "Adana", "Edirne", "Çanakkale", "Urfa", "Sivas", "Amasya", "Hatay", "Bayburt","Amasya" });
            //Console.WriteLine(list.IndexOf("amasya"));//Olmayan değerleri -1 getirir
            //Console.WriteLine(list.IndexOf("Amasya",1));
            //Console.WriteLine(list.LastIndexOf("Amasya"));
            //Console.WriteLine(list.LastIndexOf("Amasya",9));//belirtilen index değerinden sonra ara

            #endregion
            #region Contains&&ToArray
            list.AddRange(new ArrayList { "Amasya", "İzmir", "Adana", "Edirne", "Çanakkale", "Urfa", "Sivas","Antalya", "Amasya", "Hatay", "Bayburt", "Amasya" });
            //bool varMi = list.Contains("Antalya");
            //Console.WriteLine(varMi);

            //object[] iller = list.ToArray();

            //foreach (string item in iller)
            //{
            //    Console.WriteLine(item);
            //}
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == "Amasya")
                {
                    Console.WriteLine(list[i]+" "+i);
                }
                
            }
            #endregion
         
            #endregion

        }
        static void Dizi(ArrayList list)
        {
            Console.WriteLine("********");
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
 
}
