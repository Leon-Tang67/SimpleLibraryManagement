namespace SimpleLibraryManagement;

public abstract class LibraryItem
{
    private static int _nextId = 0;
    public int Id { get; }
    public string Title { get; protected init; }
    public bool IsBorrowed  { get; protected set; }
    

    protected LibraryItem()
    {
        Id = _nextId++;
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
    
    public abstract string GetDescription();
}