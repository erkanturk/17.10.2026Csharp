using System.Collections;

namespace _16_Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
           /* Stack(Yığın)
            * Queue yapısının tam tersi Last in First Out prensibi ile çalışır.
            */
           Stack yigin = new Stack();
            yigin.Push(10);
            yigin.Push("Erkan");
            yigin.Push('A');
            yigin.Push(true);
            foreach (var x in yigin)
            {
                Console.WriteLine(x);
            }
            Console.WriteLine("**********");
            yigin.Pop();//son elemanı siler
            foreach (var x in yigin)
            {
                Console.WriteLine(x);
            }
            Console.WriteLine(yigin.Peek());//sondaki elemanı yazdırır
        }
    }
}
