using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AD03
{
    internal class LibararyEngine
    {
        public delegate void BookDelegate(Book b);

        public static void ProcessBooks(List<Book> books, BookDelegate dele)
        {
            foreach (Book book in books)
            {
                dele(book);
            }
        }
    }
}
