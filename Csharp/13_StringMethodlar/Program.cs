namespace _13_StringMethodlar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string metin = "C# Dersleri Başladı";
            string[] metinler = { "Merhaba", "String", "Methodlar" };
            string ad = "Erkan";
            string soyad = "Türk";
            string bosluklu = "    Merhaba Dünya   ";

            Console.WriteLine($"String uzunluk:{metin.Length}");
            Console.WriteLine($"String Büyültme:{metin.ToUpper()}");
            Console.WriteLine($"String Küçültme:{metin.ToLower()}");

            string varMi = metin.Contains("Dersleri")?"Var":"Yok";//Contains true veya false değer dönderir.
            Console.WriteLine(varMi);

            string degistir = metin.Replace("C#", "Csharp");
            Console.WriteLine(degistir);

            string seperator = string.Join("=>", metinler);
            Console.WriteLine(seperator);
            string birlestirme = string.Concat(ad, " ", soyad);
            Console.WriteLine(birlestirme);
            string[] parts = metin.Split(' ');
            foreach (string item in parts)
            {
                Console.WriteLine(item);
            }

            string lang = "C# String Hazır Methodlar";

            string alinanMetin = lang.Substring(0,6);//0. indexden başla 6 eleman al
            Console.WriteLine(alinanMetin);

            //belirtiğim karakterle başlıyor mu ?
           // Console.WriteLine(lang.StartsWith("C#"));

            string deger = null;
            string deger2= null;
            string deger3 = "         ";
            string deger4 = "";
            string deger5;//undefined


            Console.WriteLine(string.IsNullOrEmpty(deger));//T
            Console.WriteLine(string.IsNullOrEmpty(deger3));//F // Emir  True
            Console.WriteLine(string.IsNullOrEmpty(deger4));//F // Emir True Aleyna True
            // Console.WriteLine(string.IsNullOrEmpty(deger5));
            Console.WriteLine(string.IsNullOrWhiteSpace(deger));//T
            Console.WriteLine(string.IsNullOrWhiteSpace(deger3));//T
            Console.WriteLine(string.IsNullOrWhiteSpace(deger4));//T
                                                                 // Console.WriteLine(string.IsNullOrWhiteSpace(deger5));

            Console.WriteLine(string.Equals(deger,deger4));
            Console.WriteLine(string.Equals(deger,deger2));
            Console.WriteLine(string.Equals(deger3,deger4));
            Console.WriteLine(string.Compare(deger,deger4));
            Console.WriteLine(string.Compare(deger,deger2));//karşılaştırma


            Console.WriteLine(bosluklu);
            Console.WriteLine(bosluklu.Trim());//sağ dan sol dan boşlukları siler




        }
    }
}
