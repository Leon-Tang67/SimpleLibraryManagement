namespace SimpleLibraryManagement;

public class Book : LibraryItem
{
    public Book(string title, string author, int pages, int? id) : base(title, id)
    {
        Author = author;
        Pages = pages;
    }

    private string Author { get; }
    private int Pages { get; }

    public override string GetItemType() => "Book";
    public override string GetDescription() => $"Title: {Title}, Author: {Author}, Pages: {Pages}, Id: {Id}, " +
                                               $"Availability: {(IsBorrowed ? "Unavailable" : "Available")}";
}