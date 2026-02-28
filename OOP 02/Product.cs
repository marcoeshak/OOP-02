using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;


namespace OOP_02
{
    internal class Product
    {
        public static int TotalProducts = 0;

        public int Id { get; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // Called automatically before the class is first referenced or when any static member of the class is accessed or a Child Class referenced
        // Called only ONCE per application lifetime
        // They are always private and cannot be explicitly called and Can not Have Access Modifier 
        // Cannot have parameters
        // Cannot be called directly
        // Used to initialize static fields or perform other setup tasks that only need to occur once.
        static Product()
        {
            Console.WriteLine(">>> Product Static Constructor Called (once) <<<");
            TotalProducts = 0;
        }

        public Product(string name, decimal price)
        {
            TotalProducts++;
            Id = TotalProducts;
            Name = name;
            Price = price;
        }

        public override string ToString() => $"[{Id}] {Name} - {Price:C}";
    }
}
