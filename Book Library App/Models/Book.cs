namespace Book_Library_App.Models;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public DateTime? PublishedDate { get; set; }
    public bool IsArchived { get; set; }
    public string InternalCode { get; set; } = "";

}