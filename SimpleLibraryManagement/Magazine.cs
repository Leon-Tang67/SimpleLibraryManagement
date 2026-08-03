namespace SimpleLibraryManagement;

public class Magazine : LibraryItem
{
    private int IssueNumber { get; }
    
    public Magazine (string title, int issueNumber, int? id) : base(title, id)
    {
        IssueNumber = issueNumber;
    }
    
    public override string GetItemType() => "Magazine";

    public override string GetDescription() => $"Title: {Title}, Issue Number: {IssueNumber}, Id: {Id}, " +
                                               $"Availability: {(IsBorrowed ? "Unavailable" : "Available")}";
}