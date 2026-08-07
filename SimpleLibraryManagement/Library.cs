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

    public void AddItem(LibraryItem newItem)
    {
        if (_items.Find(b => b.Id == newItem.Id) is not null)
        {
            Console.WriteLine($"Adding '{newItem.Title}' failed because ItemId: {newItem.Id} existed. Please choose another one.");
            return;
        }
        _items.Add(newItem);
    }

    public void ListAllItems()
    {
        foreach (var item in _items)
        {
            Console.WriteLine($"Type: {item.GetItemType()}, {item}");
        }
    }

    public void BorrowItemById(int itemId)
    {
        var item = _items.Find(b => b.Id == itemId);
        if (item is null)
        {
            Console.WriteLine($"Item with ItemId: {itemId} not found.");
            return;
        }
        if (item.IsBorrowed)
        {
            Console.WriteLine($"Borrow failed. '{item.Title}' is already borrowed out.");
            return;
        }
        item.BorrowItem();
        Console.WriteLine($"You have borrowed: '{item.Title}'");
    }

    public void ReturnItemById(int itemId)
    {
        var item = _items.Find(b => b.Id == itemId);
        if (item is null)
        {
            Console.WriteLine($"Item with ItemId: {itemId} not found.");
            return;
        }
        if (!item.IsBorrowed)
        {
            Console.WriteLine($"Return failed. '{item.Title}' is not borrowed.");
            return;
        }
        item.ReturnItem();
        Console.WriteLine($"You have returned: '{item.Title}'");
    }
    
    public void ListAllItemsBasedOnAvailability(bool isBorrowed)
    {
        Console.WriteLine($"\nAll {(isBorrowed ? "borrowed" : "available")} items in the library are:");
        List<LibraryItem> results = _items.FindAll(b => b.IsBorrowed == isBorrowed);
        if (results.Count == 0)
        {
            Console.WriteLine("None.");
            return;
        }
        foreach (var item in results)
        {
            Console.WriteLine($"Type: {item.GetItemType()}, {item}");
        }
    }

    public void SearchItemByTitle(string title)
    {
        var results = _items.Where(item => item.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
        if (results.Count == 0)
        {
            Console.WriteLine("No items found.");
            return;
        }
        foreach (var item in results)
        {
            Console.WriteLine($"Type: {item.GetItemType()}, {item}");
        }
    }
}