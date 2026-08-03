namespace SimpleLibraryManagement;

public abstract class LibraryItem
{
    private static int _nextId = 0;
    public int Id { get; }
    public string Title { get; }
    public bool IsBorrowed { get; private set; }
    

    protected LibraryItem(string title, int? id)
    {
        Id = id ?? _nextId++;
        Title = title;
    }
    

    public void BorrowItem()
    {
        IsBorrowed = true;
    }

    public void ReturnItem()
    {
        IsBorrowed = false;
    }

    public abstract string GetItemType();
    
    // public abstract string GetDescription();
}