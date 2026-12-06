using System.Collections;

namespace _15_Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Queue(Kuyruk yapısı)
             * Fifo (First in first out) prensibine sahip koleksiyon yapısıdır
             * Dinamik yapıya sahiptir birden fazla yapıyı tutabilir
             * Index yapısı ile çalışmaz
             * Generic yapısı mevcuttur.
             */
            #region Örnek
            //Queue queue = new Queue();
            //queue.Enqueue("Erkan");//Ekleme
            //queue.Enqueue("Türk");
            //queue.Enqueue(true);
            //queue.Enqueue(false);
            //queue.Enqueue(DateTime.Now);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            ////queue.Dequeue();//ilk elemanı siler.
            ////foreach (var item in queue)
            ////{
            ////    Console.WriteLine(item);
            ////}
            //Console.WriteLine(queue.Peek());//ilk elemanı gösterir
            //queue.Clear();//tüm yapıyı siler.
            #endregion
            #region CallCenter
            Queue kuyruk = new Queue();
            kuyruk.Enqueue("Tahsin");
            kuyruk.Enqueue("Altan");
            kuyruk.Enqueue("Onur");
            kuyruk.Enqueue("Furkan");
            kuyruk.Enqueue("İdil");
            kuyruk.Enqueue("Erkan");
            for (int i = kuyruk.Count; i >= kuyruk.Count; i--)
            {
                Thread.Sleep(3000);
                Console.WriteLine($"{i}.Sıradasınız");
                if (kuyruk.Count == 1)
                {
                    Console.WriteLine($"Sıra Sizde {kuyruk.Peek()}");
                }
                if (kuyruk.Count == 1)
                {
                    break;
                }
                kuyruk.Dequeue();
            }
            #endregion
        }
    }
}
