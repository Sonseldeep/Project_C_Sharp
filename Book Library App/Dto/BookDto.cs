namespace Book_Library_App.Dto;

public class BookDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public string PublishedYear { get; set; } = "Unknown";
   

}