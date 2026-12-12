using System.Collections;

namespace _17_Sorted_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region SortedList
            /*SortedList
             * Sıralı liste olarak adlandırılır ve anahtar değer  çiftlerini saklayan bir koleksiyon yapısıdır.
             * Key değeri daima sabit veri tipi olmalıdır ve benzersiz olmalıdır. 
             * Value değeri ise herhangi bir veri tipi olabilir ve aynı değerler tekrar edebilir.
             * Bu yapı System.Collections yapısını kullanır ve ICollection ve IEnumarable yapısını implemente etmiştir.
             * DictonaryEntry olarak geçer sözlük yapısıdır. Key ve Value değerleri ile birlikte tutulur.
             * Generic yapısı bulunmaktadır ve SortedList<TKey,TValue> olarak kullanılır.
             * Sözlük yapısında Generic kısıtlama kullanılabilir key ve value için sabit değerler verebiliriz.
             * Sözlük yapısında eğer bir değer varsa bu değer güncellenebilir.
             * Yok ise ekleme gerçekleştirir
             * Add ifadesinden sonra ilk verilen değer daima key değeridir karşılığında ise value değeri yazılırç
             */
            #endregion
            #region Örnek1
            //SortedList sortedList = new SortedList();
            //sortedList.Add("istanbul", 34);//ilk tanımda key değeri string olarak verildi ve artık bu yapı geriye kalan her 
            //                               //key değerini string almak zorundadır.
            //                               //sortedList.Add("istanbul","ist"); bu hatalı tanımdır key değerleri benzersiz olmalıdır istanbul zaten var
            //                               //sortedList.Add(06, "ankara");//hatalı işlem string olarak key değerkeri devam etmelidir.
            //sortedList.Add("ankara", "06");
            //sortedList.Add("izmir", 35);
            //sortedList.Add("çanakkale", 17);

            //foreach (var item in sortedList)
            //{
            //    Console.WriteLine(item);//sıralı liste alfabetik yada küçükten büyüğe değerleri getirir.
            //}

            //sortedList["adana"] = 01;//sözlükte yoksa ekler varsa günceller
            //sortedList["ankara"] = 03;//bu key değerini güncelledik.
            //Console.WriteLine(sortedList["adana"]);
            //foreach (DictionaryEntry item in sortedList)
            //{
            //    Console.WriteLine(item.Key+" "+ item.Value);
            //}
            //Console.WriteLine(sortedList.ContainsValue(34));//varsa true yoksa false dönderir.
            //Console.WriteLine(sortedList.ContainsKey("istanbul"));
            //sortedList.Remove("adana");

            //foreach (DictionaryEntry item in sortedList)
            //{
            //    Console.WriteLine(item.Key + " " + item.Value);
            //}
            //Console.WriteLine("***********");
            //sortedList.RemoveAt(3);//belirtilen indexdeki değeri sileriz.
            //foreach (DictionaryEntry item in sortedList)
            //{
            //    Console.WriteLine(item.Key + " " + item.Value);
            //}
            #endregion

            #region Plaka uygulaması
            //SortedList plaka = new SortedList();
            //SortedList<string,string> plakalar= new SortedList<string,string>();//generic kısıtlamadır
            ////key de value da string olacak diyoruz.
            //plaka.Add("istanbul", 34);
            //plaka.Add("adana", "01");
            //plaka.Add("adıyaman", 02);
            //plaka.Add("afyon", 03);
            //plaka.Add("ağrı", 04);
            //plaka.Add("amasya", 05);
            //plaka.Add("ankara", 06);
            //plaka.Add("antalya", 07);
            //plaka.Add("bursa", 16);
            //plaka.Add("izmir", 35);
            //plakalar.Add("istanbul", "34");
            //plakalar.Add("adana", "01");
            //plakalar.Add("adıyaman", "02");
            //plakalar.Add("afyon", "03");
            //plakalar.Add("ağrı", "04");
            //plakalar.Add("amasya", "05");
            //plakalar.Add("ankara", "06");
            //plakalar.Add("antalya", "07");
            //plakalar.Add("bursa", "16");
            //plakalar.Add("izmir", "35");

            //foreach (KeyValuePair<string,string> p  in plakalar)
            //{
            //    Console.WriteLine(p.Key+"=>"+p.Value);
            //}
            //Console.WriteLine("Şehir gir plaka bul");
            //string sehir = Console.ReadLine();

          
            //    if (plaka.ContainsKey(sehir))
            //    {
            //        Console.WriteLine(plaka[sehir]);
                    
            //    }
            //    else
            //    {
            //        Console.WriteLine("bilgiye ulaşılamadı");
                   
            //    }


            #endregion
            #region Ödev
            /* Sözlük uygulaması TR-EN
            * sozluk.Add("kitap", "book");
            * 1-Arama
            * 2-Çıkarma
            * 3-Listeleme
            * 4-Çıkış
            * Kullanıcıya bu seçimlerden birini yönlendirelim
            * ve seçimine göre işlemler yapalım
            * Eğer arama derse kullanıcı türkçe olarak girdiği 
            * kelimenin ingilizce karşılığını görecek
            * Eğer bu kelime sözlükte yoksa kullanıcıya bu 
            * kelimenin sözlükte bulunmadığını söyleyelim ve 
            * Sözlüğe eklemek isteyip istemediğini soralım 
            * eğer kullanıcı eklemek isterse bu kelimeyi sözlüğe ekleyelim
            * Çıkarmak isterse türkçe olarak girdiği kelimenin
            * ingilizce karşılığını sözlükten çıkaralım
            * 
            * 
            */
            //Key değeride string value değeridi string

            #endregion
        }
    }
}
