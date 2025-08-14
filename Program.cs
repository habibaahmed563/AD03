namespace AD03
{
    internal class Program
    {
        public delegate string ISBNDelegate();
        public delegate DateTime PublicationDateDelegate();
        static void Main(string[] args)
        {

        var books = new List<Book>
        {
            new Book("11","Book1",new string[]{"Habiba","Ahmed"},new DateTime(2024-3-1),150),
            new Book("22","Book2",new string[]{"mariam","sayed"},new DateTime(2025-5-7),160),
        };

            LibararyEngine engine = new LibararyEngine();

            BookFunctions bf1 = new BookFunctions(books[0]);
            ISBNDelegate isbnDelegate = bf1.GetISBN;
            Console.WriteLine("User Defined Delegate (GetISBN): " + isbnDelegate());
            Console.WriteLine("===================================");

            Func<DateTime> pubDateFunc = bf1.GetPublicationDate;
            Console.WriteLine("Built-in Delegate Func<> (GetPublicationDate): " + pubDateFunc());
            Console.WriteLine("===================================");

            ISBNDelegate anonymousIsbn = delegate ()
            {
                return bf1.GetISBN();
            };
            Console.WriteLine("Anonymous Method (GetISBN): " + anonymousIsbn());

            Console.WriteLine("=============================================");

            PublicationDateDelegate lambdaPubDate = () => bf1.GetPublicationDate();
            Console.WriteLine("Lambda Expression (GetPublicationDate): " + lambdaPubDate());


            Console.WriteLine("===================================");

            LibararyEngine.ProcessBooks(books, b => Console.WriteLine("ISBN: " + b.ISBN));

        }
    }
}
