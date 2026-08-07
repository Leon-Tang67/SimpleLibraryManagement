// See https://aka.ms/new-console-template for more information

using System;

namespace SimpleLibraryManagement
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Library library = new Library();

            Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 180, null);
            Book book2 = new Book("To Kill a Mockingbird", "Harper Lee", 281, null);
            Book book3 = new Book("Three-body Problem", "Cixin Liu", 557, 1);
            Magazine magazine1 = new Magazine ("National Geographic", 12345678, null);

            library.AddItem(book1);
            library.AddItem(book2);
            library.AddItem(book3);
            library.AddItem(magazine1);

            Console.WriteLine("\nAll items in the library:");
            library.ListAllItems();

            Console.WriteLine("\nBorrowing 'The Great Gatsby'...");
            library.BorrowItemById(book1.Id);

            Console.WriteLine("\nAll items in the library after borrowing:");
            library.ListAllItems();
            
            Console.WriteLine("\nBorrowing 'The Great Gatsby'...");
            library.BorrowItemById(book1.Id);
            
            Console.WriteLine("\nBorrowing item with id: 5...");
            library.BorrowItemById(5);

            library.ListAllItemsBasedOnAvailability(false);
            library.ListAllItemsBasedOnAvailability(true);

            Console.WriteLine("\nReturning 'The Great Gatsby'...");
            library.ReturnItemById(book1.Id);
            
            Console.WriteLine("\nBorrowing item with id: 10...");
            library.BorrowItemById(10);

            Console.WriteLine("\nAll items in the library after returning: ");
            library.ListAllItems();
            
            library.ListAllItemsBasedOnAvailability(false);
            library.ListAllItemsBasedOnAvailability(true);
            
            Console.WriteLine("\nReturning 'The Great Gatsby'...");
            library.ReturnItemById(book1.Id);

            Console.WriteLine("\nSearch for 'gatsby'...");
            library.SearchItemByTitle("n");
        }
    }
}