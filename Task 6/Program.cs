using System;
using System.Linq;
using Task6;

class Program
{
    static void Main(string[] args)
    {
        Tour[] tours =
        [
            new("Lanee", "Dharan", 8000, 3, false),
            new("Krishna", "Bangkok", 45000, 5, true),
            new("Hari", "Chitwan", 12000, 4, false),
            new("Gopal", "Dubai", 60000, 6, true),
            new("Anita", "Lumbini", 15000, 5, false),
            new("Rahul", "Malaysia", 38000, 7, true),
        ];

  
        var filteredTours = tours
            .Where(t => t.Price > 10000 && t.DurationInDays > 4);

     
        var projectedTours = filteredTours
            .Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price
            });

       
        var sortedTours = projectedTours
            .OrderBy(t => t.Category)    
            .ThenBy(t => t.Price);

      
        Console.WriteLine("\n=======================");
        Console.WriteLine("   Tour Summary Report");
        Console.WriteLine("=======================\n");

        foreach (var t in sortedTours)
        {
            Console.WriteLine($"Customer: {t.CustomerName}");
            Console.WriteLine($"Destination: {t.Destination}");
            Console.WriteLine($"Category: {t.Category}");
            Console.WriteLine($"Price: Rs. {t.Price}");
            Console.WriteLine("---------------------------");
        }
    }
}