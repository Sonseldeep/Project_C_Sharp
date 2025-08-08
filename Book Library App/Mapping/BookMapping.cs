using Book_Library_App.Dto;
using Book_Library_App.Models;

namespace Book_Library_App.Mapping;

public static  class BookMapping
{
    public static BookDto ToDto(this Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            PublishedYear = book.PublishedDate?.Year.ToString() ?? "Unknown"
        };
    }
    
}