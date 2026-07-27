using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public record Person(string Name, int Age);

class Program
{
    static async Task Main()
    {
        var people = new List<Person>
        {
            new("Alice", 31),
            new("Bob", 19),
            new("Charlie", 42)
        };

        // LINQ query
        var adults = people
            .Where(p => p.Age >= 21)
            .OrderBy(p => p.Name);

        Console.WriteLine("Adults:");

        foreach (var person in adults)
        {
            Console.WriteLine($"{person.Name} ({person.Age})");
        }

        // Async programming
        string result = await GetMessageAsync();
        Console.WriteLine(result);

        // Pattern matching
        foreach (var person in people)
        {
            Console.WriteLine(person switch
            {
                { Age: >= 40 } => $"{person.Name} is a senior employee",
                { Age: >= 21 } => $"{person.Name} is an adult",
                _ => $"{person.Name} is under 21"
            });
        }
    }

    static async Task<string> GetMessageAsync()
    {
        await Task.Delay(500);
        return "Async operation complete!";
    }
}