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
            Book book3 = new Book("Three-body Problem", "Cixin Liu", 557, null);
            Magazine magazine1 = new Magazine ("National Geographic", 12345678, null);
            
            User user1 = new User("John Doe");
            User user2 = new User("Jane Smith");
            User user3 = new User("Bob Johnson");

            library.AddItem(book1);
            library.AddItem(book2);
            library.AddItem(book3);
            library.AddItem(magazine1);

            Console.WriteLine("\nAll items in the library:");
            library.ListAllItems();

            Console.WriteLine($"\n'{user1.Name}' is borrowing {book1.Title}...");
            library.BorrowItemById(book1.Id, user1);
            Console.WriteLine($"\n'{user1.Name}' is borrowing {book1.Title}...");
            library.BorrowItemById(book1.Id, user1);
            Console.WriteLine($"\n'{user1.Name}' is borrowing {book2.Title}...");
            library.BorrowItemById(book2.Id, user1);
            Console.WriteLine($"\n'{user1.Name}' is borrowing {book3.Title}...");
            library.BorrowItemById(book3.Id, user1);
            Console.WriteLine($"\n'{user1.Name}' is borrowing {magazine1.Title}...");
            library.BorrowItemById(magazine1.Id, user1);
            
            Console.WriteLine($"\n'{user3.Name}' is borrowing {book1.Title}...");
            library.BorrowItemById(book1.Id, user3);
            
            Console.WriteLine($"\n'{user3.Name}' is returning {book1.Title}...");
            library.ReturnItemById(book1.Id, user3);

            Console.WriteLine("\nAll items in the library after borrowing:");
            library.ListAllItems();
            
            Console.WriteLine($"\n'{user2.Name}' is borrowing {book1.Title}...");
            library.BorrowItemById(book1.Id, user2);
            
            Console.WriteLine($"\n'{user2.Name}' is borrowing item with id: 5...");
            library.BorrowItemById(5, user2);

            library.ListAllItemsBasedOnAvailability(false);
            library.ListAllItemsBasedOnAvailability(true);

            Console.WriteLine($"\n'{user1.Name}' is returning {book1.Title}...");
            library.ReturnItemById(book1.Id, user1);
            
            Console.WriteLine($"\n'{user3.Name}' is borrowing item with id: 10...");
            library.BorrowItemById(10, user3);

            Console.WriteLine("\nAll items in the library after returning: ");
            library.ListAllItems();
            
            library.ListAllItemsBasedOnAvailability(false);
            library.ListAllItemsBasedOnAvailability(true);
            
            Console.WriteLine($"\n'{user3.Name}' is returning {book1.Title}...");
            library.ReturnItemById(book1.Id, user3);

            Console.WriteLine("\nSearch for 'gatsby'...");
            library.SearchItemByTitle("gatsby");
        }
    }
}