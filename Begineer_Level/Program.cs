internal class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = [10, 60, 45, 80, 30];
        // Get numbers greater than 50

        var greaterThanFifty = numbers.Where(x => x > 50);

        foreach (var number in greaterThanFifty)
        {
            Console.WriteLine(number);
        }
        
        // sort numbers ascending

        var sortedNumbers = numbers.OrderBy(x => x);
        Console.WriteLine("-------------");
        foreach (var number in sortedNumbers)
        {
            Console.WriteLine(number);
        }
    }
}