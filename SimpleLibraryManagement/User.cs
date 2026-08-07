namespace SimpleLibraryManagement;

public class User
{
    public string Name { get; }
    public int UserId { get; }
    private static int _nextUserId = 0;
    public List<LibraryItem> BorrowedItems { get; }
    public int LimitOfBorrowedItems = 3;

    public User(string name, int? userId = null)
    {
        Name = name;
        UserId = userId ?? _nextUserId++;
        BorrowedItems = new List<LibraryItem>();
    }

    public void BorrowItem(LibraryItem item)
    {
        if (BorrowedItems.Count < LimitOfBorrowedItems)
        {
            BorrowedItems.Add(item);
        }
    }
    
    public void ReturnItem(LibraryItem item)
    {
        BorrowedItems.Remove(item);
    }
    
    public void ListAllBorrowedItems()
    {
        foreach (var item in BorrowedItems)
        {
            Console.WriteLine($"{item.Title} - {item.Id}");
        }
    }
}