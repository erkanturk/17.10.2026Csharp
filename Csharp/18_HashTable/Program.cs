using System.Collections;

namespace _18_HashTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*HashTable Düzensiz sözlük olarak adlandırılır
             * Sortedlist yapısına benzer key value ilişkisi vardır fakat key değerleri dinamik yapıdadır.
             * burada tek koşul  benzersiz olmalarıdırç
             * key değeride dinamik tutulur value da dinamik olarak tutulur
             * Sorted list yapısından daha hızlı çalışır.
             * Değerler random olarak gelir.
             */
            Hashtable table = new Hashtable();
            table.Add("ABC",123);
            table.Add('A', 65);
            table.Add(66, 'B');
            table.Add(true, false);
            table.Add(DateTime.Now, DateTime.UtcNow);
            table.Add(111, 222);
            table.Add(123.456, 654.321);
            foreach (DictionaryEntry item in table)
            {
                Console.WriteLine(item.Key+" "+item.Value);
            }
           // HashSet<string> keys = new HashSet<string>(); key değerleri dinamik değil belirtiğim tipte olmak zorunda.
          
        }
    }
}
