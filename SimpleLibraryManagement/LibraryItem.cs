namespace SimpleLibraryManagement;

public abstract class LibraryItem
{
    private static int _nextId = 0;
    public int Id { get; }
    public string Title { get; }
    public bool IsBorrowed { get; private set; }
    public User? Borrower { get; private set; }
    

    protected LibraryItem(string title, int? id)
    {
        Id = id ?? _nextId++;
        Title = title;
    }
    

    public void BorrowItem(User borrower)
    {
        IsBorrowed = true;
        Borrower = borrower;
        Borrower.BorrowItem(this);
    }

    public void ReturnItem(User borrower)
    {
        IsBorrowed = false;
        Borrower = null;
        borrower.ReturnItem(this);
    }

    public abstract string GetItemType();
    
    // public abstract string GetDescription();
}