using Book_Library_App.Mapping;
using Book_Library_App.Models;

namespace Book_Library_App;

internal class Program
{
    private static void Main(string[] args)
    {
        List<Book> books = [
            new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", PublishedDate = new DateTime(2008, 8, 1), IsArchived = false, InternalCode = "CLN001" },
            new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", PublishedDate = null, IsArchived = false, InternalCode = "PRG002" },
            new Book { Id = 3, Title = "Design Patterns", Author = "Erich Gamma", PublishedDate = new DateTime(1994, 10, 21), IsArchived = true, InternalCode = "DSP003" }
        ];
        
        // Mapping
        var bookDtos = books
            .Select(b => b.ToDto())
            .ToList();
        
        Console.WriteLine("Books Dto");
        foreach (var bookDto in bookDtos)
        {
            Console.WriteLine($"Id: {bookDto.Id}, Title: {bookDto.Title}, Author: {bookDto.Author}, Published Year: {bookDto.PublishedYear}");
        }
    }
}