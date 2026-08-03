using System;
using System.Collections.Generic;

namespace SimpleLibraryManagement;

public class Library
{
    List<LibraryItem> items;

    public Library()
    {
        items = new List<LibraryItem>();
    }

    public void AddBook(LibraryItem newItem)
    {
        items.Add(newItem);
    }

    public void ListAllItems()
    {
        foreach (var item in items)
        {
            Console.WriteLine($"Type: {item.GetItemType()}, {item.GetDescription()}");
        }
    }

    public void BorrowBookById(int itemId)
    {
        var item = items.Find(b => b.Id == itemId);
        if (item != null && !item.IsBorrowed)
        {
            item.BorrowItem();
            Console.WriteLine($"You have borrowed: {item.Title}");
        }
        else
        {
            Console.WriteLine("This item is either not found or already borrowed.");
        }
    }

    public void ReturnItemById(int bookId)
    {
        var item = items.Find(b => b.Id == bookId);
        if (item != null && item.IsBorrowed)
        {
            item.ReturnItem();
            Console.WriteLine($"You have returned: {item.Title}");
        }
        else
        {
            Console.WriteLine("This item is either not found or already returned.");
        }
    }
}