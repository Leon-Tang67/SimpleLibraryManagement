// See https://aka.ms/new-console-template for more information

using System;

namespace SimpleLibraryManagement
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Library library = new Library();

            Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 180);
            Book book2 = new Book("To Kill a Mockingbird", "Harper Lee", 281);
            Magazine magazine1 = new Magazine ("National Geographic", 12345678);

            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(magazine1);

            Console.WriteLine("All items in the library:");
            library.ListAllItems();

            Console.WriteLine("\nBorrowing 'The Great Gatsby'...");
            library.BorrowBookById(book1.Id);

            Console.WriteLine("\nAll items in the library after borrowing:");
            library.ListAllItems();
            
            Console.WriteLine("\nBorrowing 'The Great Gatsby'...");
            library.BorrowBookById(book1.Id);

            Console.WriteLine("\nReturning 'The Great Gatsby'...");
            library.ReturnItemById(book1.Id);

            Console.WriteLine("\nAll items in the library after returning: ");
            library.ListAllItems();
            
            Console.WriteLine("\nReturning 'The Great Gatsby'...");
            library.ReturnItemById(book1.Id);
        }
    }
}