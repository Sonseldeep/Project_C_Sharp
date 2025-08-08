using Student_Management_App.Domain_Model;
using Student_Management_App.Mappers;

namespace Student_Management_App;

internal static class Program
{
    private static void Main(string[] args)
    {
        List<Student> students = [
            new Student
            {
                Id = 1,
                FirstName = "Sandeep",
                LastName = "Shrestha",
                Email = "sandeep@example.com",
                Password = "SuperSecret123",
                DateOfBirth = new DateOnly(2003, 5, 15)
            },
            new Student
            {
                Id = 2,
                FirstName = "Aayush",
                LastName = "Khadka",
                Email = "aayush@example.com",
                Password = "AnotherSecret",
                DateOfBirth = new DateOnly(2002, 10, 5)
            }
        ];
        
        // Mapping
        var studentDtos = students
            .Select(s => s.MapToDto())
            .ToList();

        Console.WriteLine("Students Dto");

        foreach (var studentDto in studentDtos)
        {
            Console.WriteLine($"Id: {studentDto.Id}, Name: {studentDto.FullName}, Email: {studentDto.Email}, Age: {studentDto.Age}");
        }

    }
}