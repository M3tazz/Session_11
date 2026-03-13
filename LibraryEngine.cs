using System;
using System.Collections.Generic;
using System.Text;

namespace Session_11
{
    using System;
    using static Session_11.BookFunctions;

    public class LibraryEngine
    {
        public static void ProcessBooks(Book[] books, BookDelegate fPtr)
        {
            foreach (Book b in books)
            {
                Console.WriteLine(fPtr(b));
            }
        }

        internal static void ProcessBooks(Book[] books, Func<Book, string> getTitle)
        {
            throw new NotImplementedException();
        }
    }

}
