using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class Book
    {
        private string Author;
        private string ISBN;
        private string Title;

        public Book(string bookTitle, string bookAuthor, string bookISBN)
        {
            Title = bookTitle;
            Author = bookAuthor;
            ISBN = bookISBN;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Book title: {Title}");
            Console.WriteLine($"Book author: {Author}");
            Console.WriteLine($"Book ISBN: {ISBN}");
            Console.WriteLine();
        }

        public string title
        {
            get { return Title; }
            set { Title = value; }
        }

        public string author
        {
            get { return Author; }
            set { Author = value; }
        }

        public string isbn
        {
            get { return ISBN; }
            set { ISBN = value; }
        }
    }
}

