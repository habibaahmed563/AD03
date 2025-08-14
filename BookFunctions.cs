using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AD03
{
    internal class BookFunctions
    {
        private Book book;

        public BookFunctions(Book book)
        {
            this.book = book;
        }

        public string GetISBN()
        {
            return book.ISBN;
        }

        public DateTime GetPublicationDate()
        {
            return book.PublicationDate;
        }
    }
}
