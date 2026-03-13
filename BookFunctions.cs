using System;
using System.Collections.Generic;
using System.Text;

namespace Session_11
{
    public static class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
            return B.Authors != null ? string.Join(", ", B.Authors) : "Unknown";
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString("C"); // عرض السعر بالعملة
        }

        public static string GetISBN(Book B)
        {
            return B.ISBN;
        }

        public static string GetPublicationDate(Book B)
        {
            return B.PublicationDate.ToShortDateString();
        }
    }
}
