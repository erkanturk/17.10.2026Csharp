namespace _20_Class_3_Static_NonStatic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Araba araba = new Araba();//Arabadan nesne oluşturulur bu nesne her seferinde yeni değer için çağırılır.
            araba.Kaydet();
            araba.Kaydet2();

            //Araba2 araba2 = new Araba2();//Static yapılardan nesne oluşturulamaz 
            Araba2.Kaydet();
            Console.WriteLine();

            Random random = new Random();


        }
    }
}
