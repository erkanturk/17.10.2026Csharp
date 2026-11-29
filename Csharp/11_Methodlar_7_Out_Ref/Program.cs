namespace _11_Methodlar_7_Out_Ref
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ref
            /* Ref var olan bir değeri method içerisine gönderip bu değeri güncelleyip dışarıya çıkartmak için 
             * kullanılan bir yöntemdir 
             * Ref ile referans gösterdiğimiz yapının bir değeri olmalıdır bu değeri güncelleyip dışarı 
             * çıkarmamıza olanak tanır
             * 
             */
            #endregion
            #region Ref
            //int s = 10;
            //int s2 = 20;
            //int s3 = 30;
            //Console.WriteLine(s);
            //Console.WriteLine(s2);
            //Console.WriteLine(s3);
            //RefMethod(ref s, ref s2, ref s3);
            //Console.WriteLine(s);
            //Console.WriteLine(s2);
            //Console.WriteLine(s3);

            //double x = 10;
            //double x2 = 20;
            //double x3 = 30;
            //Console.WriteLine(RefMethod2(ref x,ref x2,ref x3));
            //Console.WriteLine(x);
            //Console.WriteLine(x2);
            //Console.WriteLine(x3);

            //object y = "Metin";
            //object y2 = 123.45;
            //Console.WriteLine(y);
            //Console.WriteLine(y2);
            //RefMethod3(ref y,ref y2);
            //Console.WriteLine(y);
            //Console.WriteLine(y2);
            //Console.WriteLine(y.GetType());
            //Console.WriteLine(y2.GetType());
            #endregion
            #region Out
            /* Out yapısı ile ref yapısı birbirine benzer out da değer null olarak gönderilir refde bir değer referans alınır
             * out yapısı null olarak giden değeri alır ve güncelleyip güncel yapıyı dışarı çıkarır.
             */
           
            int s;
            int s2;
           
            Outlu(out s,out s2);
            Console.WriteLine(s);
            Console.WriteLine(s2);
            string metin;
            string metin2;
            Outlu2(out metin,out metin2);
            Console.WriteLine(metin);
            Console.WriteLine(metin2);
            #endregion
        }
        #region ref method
        //ref yapısı güncellemeye tabi  tutar  gelen veri değişir dışarıya farklı çıkabilir
        //static void RefMethod(ref int sayi, ref int sayi2, ref int sayi3)
        //{
        //    sayi = 40;
        //    sayi2 = 50;
        //    sayi3 = 60;
        //}
        //static double RefMethod2(ref double s1, ref double s2, ref double s3)
        //{
        //    s1 = 123.45;
        //    s2 = 223.45;
        //    s3 = 323.45;

        //    return s1;
        //}
        static void RefMethod3(ref object value, ref object value2)
        {
            value2 = (int)123;
            value = (char)'A';
        }
        #endregion
        #region out
        static void Outlu(out int sayi, out int say2)
        {
            say2 = 100;
            sayi = 200;
        }
        static void Outlu2(out string x, out string y)
        {
            x = "deneme";
            y = "test";
        }
        #endregion
    }
}
