using Student_Management_App.Domain_Model;
using Student_Management_App.Dtos;

namespace Student_Management_App.Mappers;

// maping garda class static garaune
public static class StudentMapper
{
    public static StudentDto MapToDto( this Student student)
    {
        // selective matra return garana xa vane return ... gareko
        return new StudentDto
        {
            Id = student.Id,
            FullName = $"{student.FirstName} {student.LastName}",
            Email = student.Email,
            Age = DateTime.Now.Year - student.DateOfBirth.Year

        };
        
        
    }
    
}