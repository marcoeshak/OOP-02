using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace OOP_02
{
    internal class Book
    {
        public string ISBN { get; }
        public string Title { get; set; }

        public Book(string isbn, string title)
        {
            ISBN = isbn;
            Title = title;
        }

        public override string ToString() => $"{ISBN} : {Title}";
    }
}
