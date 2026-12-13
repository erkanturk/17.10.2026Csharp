using System;
using System.Collections.Generic;
using System.Text;

namespace _20_Class_2
{
    internal class Products
    {
        public int Id { get; set; } = 1;
        public string Name { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public double Price { get; set; }

        public void CreateProduct()
        {
            Console.WriteLine("Ürün Adı");
            Name = Console.ReadLine();
            Console.WriteLine("Ürün Açıklaması");
            Description = Console.ReadLine();
            Console.WriteLine("Stok");
            Stock = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ürün Fiyatı");
            Price = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Ürün Adı:{Name} Açıklama:{Description} Fiyat:{Price} Stok:{Stock} Ürün No:{Id}");

        }

    }
}
