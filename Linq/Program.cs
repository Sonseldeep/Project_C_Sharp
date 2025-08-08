namespace Linq;

internal class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = [10,60,45,80,30,2,67,91,12,34,56,78,90];
        
        // Get numbers greater than 50
        var greaterThanFifty = numbers.Where(x => x > 50);
        Console.WriteLine("Numbers greater than 50:");
        foreach (var number in greaterThanFifty)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine("-------------");
        var numberInDescendingOrder = numbers.OrderByDescending(x => x);
        Console.WriteLine("Numbers in descending order:");
        foreach (var number in numberInDescendingOrder)
        {
            Console.WriteLine(number);
        }
    }
}