namespace Linq_Project;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int Age { get; set; }
    public required string Role { get; set; }
}



internal class Program
{
    private static void Main(string[] args)
    {
        
        List<User> users =
        [
            new User { Id =1, Name = "Sandeep", Age = 21, Role = "Admin" },
            new User { Id =2, Name = "Ravi", Age = 22, Role = "User" },
            new User { Id =3, Name = "Ovan", Age = 18, Role = "User" },
            new User { Id =4, Name = "Sangam", Age = 24, Role = "Moderator" },
            new User { Id =5, Name = "Sasank", Age = 25, Role = "Admin" },
            new User { Id =6, Name = "Mausam", Age = 26, Role = "User" },
            new User { Id =7, Name = "Muskan", Age = 17, Role = "Admin" },
            
        ];
        
        
        // filtering: get users with age greater than 22

        var adults = users.Where(x => x.Age > 22);
        Console.WriteLine("Adults: ");
        foreach (var user in adults)
        {
            Console.WriteLine($"- {user.Name}, Age: {user.Age}");
        }

        Console.WriteLine();
        
        // searching: find user with Id
        var userWithId = users.SingleOrDefault(x => x.Id == 3);
        Console.WriteLine($"{userWithId?.Name ?? "Not exists"}, {userWithId?.Age}");
        Console.WriteLine();
        
        // Projection: get name and role
        // simple way maa DTO send gareko jasto hunxa
        // from entire users, only wants the Name and Role, not the entire object
        // so new anonymous object banako, tesmaa only Name and Role properties are selected
        
        // Rules; 
        // if purai return garne vaye no need to use new keyword
        // var allUsers = users.Select(x => x);
        
        // if i want to extract specific fields then use new {}
        
        var userWithNameAndRole = users.Select(x => new {x.Name, x.Role});
        Console.WriteLine("Users with Name and Role:");
        foreach (var user in userWithNameAndRole)
        {
            Console.WriteLine($"{user.Name} -- {user.Role}");
        }

        Console.WriteLine();
        
        // Sorting; Order users by Age ascending

        var sortedUsersByAge = users.OrderBy(x => x.Age);
        Console.WriteLine("Users sorted by Age:");
        foreach (var user in sortedUsersByAge)
        {
            Console.WriteLine($"- {user.Name}, Age: {user.Age}");
        }

        Console.WriteLine();
        
      // Pagination : get page 2 i.e page size  =
      var pageSize = 2;
      var pageNumber = 2; // here page 2 means skip 2
      var pagination = users.Skip((pageNumber -1) *pageSize).Take(pageSize);
      
        Console.WriteLine($"Page size  {pageSize}:");
        foreach (var user in pagination)
        {
            Console.WriteLine($"{user.Name}, Age: {user.Age}, Role: {user.Role}");
        }

        Console.WriteLine();
        
        // Counting

        var adminCount = users.Count(x => x.Role == "Admin");
        Console.WriteLine($"Number of Admins: {adminCount}");
        Console.WriteLine();
        
        var userCount = users.Count(x => x.Role == "User");
        Console.WriteLine($"Number of Users: {userCount}");
        Console.WriteLine();
        
        var moderatorCount = users.Count(x => x.Role == "Moderator");
        Console.WriteLine($"Number of Moderators: {moderatorCount}");
        Console.WriteLine();
        
        // Any: check if any user is an Admin
        var anyAdmin = users.Any(x => x.Role == "Admin");
        Console.WriteLine($"Is there any Admin? {anyAdmin}");
    }
}