using System;
using System.Collections.Generic;
using System.Text;

namespace Session_11
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        // Constructor
        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        // ToString override
        public override string ToString()
        {
            string authors = Authors != null ? string.Join(", ", Authors) : "Unknown";
            return $"ISBN: {ISBN}\nTitle: {Title}\nAuthors: {authors}\nPublication Date: {PublicationDate.ToShortDateString()}\nPrice: {Price:C}";
        }
    }
}
