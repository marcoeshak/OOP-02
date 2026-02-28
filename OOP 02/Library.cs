using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace OOP_02
{
    internal class Library
    {
        private List<Book> _books = new List<Book>();

        public string Name { get; }
        public int BookCount => _books.Count;

        public Library(string name)
        {
            Name = name;
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        #region Indexer Overloading 
        // Indexer to access books by index
        public Book this[int index]
        {
            get
            {
                if (index >= 0 && index < _books.Count)
                    return _books[index];
                return null;
            }
        }
        // Indexer to access books by ISBN
        public Book this[string isbn]
        {
            get
            {
                foreach (var book in _books)
                {
                    if (book.ISBN == isbn)
                        return book;
                }
                return null;
            }
        }
        #endregion
    }
}
