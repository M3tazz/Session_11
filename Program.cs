namespace Session_11
{
    internal class Program
    {
        static void Main()
        {
            Book[] books =
            {
            new Book("123","C# Basics", new[]{"Ali","Omar"}, new DateTime(2020,1,1),100),
            new Book("456","ASP.NET", new[]{"Sara"}, new DateTime(2021,5,10),150)
        };

            // 1️⃣ User Defined Delegate
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

            // 2️⃣ Built-in Delegate (Func)
            Func<Book, string> func = BookFunctions.GetAuthors;

            foreach (var b in books)
                Console.WriteLine(func(b));

            // 3️⃣ Anonymous Method
            LibraryEngine.ProcessBooks(books, delegate (Book b)
            {
                return b.ISBN;
            });

            // 4️⃣ Lambda Expression
            LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());
        }
    }
}
