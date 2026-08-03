namespace SimpleLibraryManagement;

public class Magazine : LibraryItem
{
    private int IssueNumber { get; set; }
    
    public Magazine (string title, int issueNumber)
    {
        Title = title;
        IssueNumber = issueNumber;
        IsBorrowed = false;
    }
    
    public override string GetItemType() => "Magazine";

    public override string GetDescription() => $"Title: {Title}, Issue Number: {IssueNumber}, Id: {Id}, " +
                                               $"Availability: {(IsBorrowed ? "Unavailable" : "Available")}";
}