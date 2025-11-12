using System;
using System.Collections.Generic;

namespace LibraryManagement
{
    // Base class representing a Book
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        // Constructor
        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        // Method to display book details
        public void DisplayBookInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Year: {Year}");
        }
    }

    // Derived class for E-books (with additional property)
    public class EBook : Book
    {
        public double FileSizeMB { get; set; }

        // Constructor
        public EBook(string title, string author, int year, double fileSizeMB)
            : base(title, author, year)
        {
            FileSizeMB = fileSizeMB;
        }

        // Overridden method to display additional info
        public new void DisplayBookInfo()
        {
            base.DisplayBookInfo();
            Console.WriteLine($"File Size: {FileSizeMB} MB");
        }
    }

    // Library class to manage a list of books
    public class Library
    {
        private List<Book> books = new List<Book>();

        // Method to add a book to the library
        public void AddBook(Book book)
        {
            books.Add(book);
        }

        // Method to display all books in the library
        public void DisplayLibrary()
        {
            Console.WriteLine("Library Inventory:");
            foreach (var book in books)
            {
                book.DisplayBookInfo();
                Console.WriteLine("-------------------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creating instances of Book and EBook
            Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 1925);
            EBook ebook1 = new EBook("The Catcher in the Rye", "J.D. Salinger", 1951, 1.5);

            // Creating library instance and adding books
            Library library = new Library();
            library.AddBook(book1);
            library.AddBook(ebook1);

            // Displaying all books in the library
            library.DisplayLibrary();
        }
    }
}