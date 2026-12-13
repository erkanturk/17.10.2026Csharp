namespace _20_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Erişim belirleyiciler
            /*Data Access Modifiers (Erişim belirleyici)
             * Private:Sadece tanımlandığı alanda kullanıma açıkttır. Tanımlandığı sınıf içerisinden erişilebilir.
             * Sınıf yapılarına doğrudan private keywordünü veremeyiz içerisinde bulunan özellikler private olarak tanımlanır.
             * 
             * Public:Aynı Solition çatısı altında her yerden ulaşıma açık erişim belirleyicidir
             * Sınıf ve üyeleri public tanımlanabilir.
             * 
             * Internal: Aynı proje içerisinde kullanıma açık fakat Solition çatısı altında bulunan diğer projelerin
             * erişimine kapalıdır bu yapınun üyeleri de internal tanımlanabilir sınıfa da internal diyebiliriz.
             * 
             * Protected:Sadece kalıtım (Miras/İnheritance) yolu ile çalışan yapılardır.
             * 
             * Sealed:Sealed keywordü mühürlü sınıf olarak belirlenir ve kalıtımı engeller miras alınamaz olarak işaretlenir.
             * 
             * InternalProtected:Aynı proje çatısı altında yada miras yolu ile kullanılan yapılar.
             * 
             */
            #endregion
            Ogrenci ogrenci = new Ogrenci();
            //ogrenci. öğrencide bulunan değerler private olduğu için erişime kapalıs
            Ogretmen ogretmen = new Ogretmen();
            ogretmen.AdSoyad = "Erkan Türk";
            ogretmen.Brans = "Yazılım";
            ogretmen.OgretmenNo = 1453;
            ogretmen.OgretmenBilgi();
        }
    }
}
