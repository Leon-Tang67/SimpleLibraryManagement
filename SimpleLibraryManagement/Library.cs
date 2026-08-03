using System;
using System.Collections.Generic;

namespace SimpleLibraryManagement;

public class Library
{
    private readonly List<LibraryItem> _items;

    public Library()
    {
        _items = new List<LibraryItem>();
    }

    public void AddBook(LibraryItem newItem)
    {
        _items.Add(newItem);
    }

    public void ListAllItems()
    {
        foreach (var item in _items)
        {
            Console.WriteLine($"Type: {item.GetItemType()}, {item.GetDescription()}");
        }
    }

    public void BorrowBookById(int itemId)
    {
        var item = _items.Find(b => b.Id == itemId);
        if (item is null)
        {
            Console.WriteLine("Item not found.");
            return;
        }
        if (item.IsBorrowed)
        {
            Console.WriteLine($"Item is already borrowed out: {item.Title}");
            return;
        }
        item.BorrowItem();
        Console.WriteLine($"You have borrowed: {item.Title}");
    }

    public void ReturnItemById(int bookId)
    {
        var item = _items.Find(b => b.Id == bookId);
        if (item is null)
        {
            Console.WriteLine("Item not found.");
            return;
        }
        if (!item.IsBorrowed)
        {
            Console.WriteLine($"Item is not borrowed: {item.Title}");
            return;
        }
        item.ReturnItem();
        Console.WriteLine($"You have returned: {item.Title}");
    }
}