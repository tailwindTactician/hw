 
using ClassTask;
var cities = new List<City>
{
    new City { Id = 1, Name = "New York" },
    new City { Id = 2, Name = "Los Angeles" },
    new City { Id = 3, Name = "Chicago" },
    new City { Id = 4, Name = "Houston" },
    new City { Id = 5, Name = "Phoenix" }
};

var people = new List<Person>
{
    new Person { Id = 1, Name = "Alice", Age = 25, CityId = 1 },
    new Person { Id = 2, Name = "Bob", Age = 30, CityId = 2 },
    new Person { Id = 3, Name = "Charlie", Age = 22, CityId = 3 },
    new Person { Id = 4, Name = "David", Age = 28, CityId = 4 },
    new Person { Id = 5, Name = "Eve", Age = 20, CityId = 5 },
    new Person { Id = 6, Name = "Frank", Age = 27, CityId = 1 }
};
Console.WriteLine("----------------------------------------------------------1");
var task1 = people.Where(p => p.Age > 25)
    .Select(p => new { p.Name, p.Age });
Console.WriteLine();
foreach (var p in task1)
    Console.WriteLine($"{p.Name}, {p.Age}");


Console.WriteLine("----------------------------------------------------------2");
foreach (var g in people.GroupBy(p => p.CityId))
{
    var youngest = g.OrderBy(p => p.Age).First();
    var cityName = cities.First(c => c.Id == g.Key).Name;
    Console.WriteLine($"{cityName}: {youngest.Name} - {youngest.Age}");
}

Console.WriteLine("------------------------------------------------------------3");
var task3 = people
    .GroupBy(p => p.Name[0]);

Console.WriteLine();
foreach (var g in task3)
{
    Console.WriteLine($"Буква '{g.Key}':");
    foreach (var p in g) Console.WriteLine($"  {p.Name}");
}

Console.WriteLine("-------------------------------------------------------------4");
var task4 = people
    .Join(cities,
        p => p.CityId,
        c => c.Id,
        (p, c) => new { PersonName = p.Name, CityName = c.Name });

Console.WriteLine();
foreach (var item in task4) Console.WriteLine($"{item.PersonName} → {item.CityName}");
Console.WriteLine("-------------------------------------------------------------5");
var vowels = "AEIOUАЕЁИОУЫЭЮЯ".ToCharArray();
var task5 = people
    .Where(p => vowels.Contains(char.ToUpper(p.Name[0])))
    .Sum(p => p.Age);

Console.WriteLine($": Сумма возрастов (имя на гласную) = {task5}");
Console.WriteLine("-------------------------------------------------------------6");
var task6 = people
    .GroupBy(p => char.ToUpper(p.Name[0]))
    .Select(g => new { Letter = g.Key, Count = g.Count() })
    .OrderBy(x => x.Letter);

Console.WriteLine("\nTask 6:");
foreach (var g in task6) Console.WriteLine($"{g.Letter} → {g.Count} человек");
 Console.WriteLine("----------------------------------------------------------8");
var task8 = people.Where(p => p.Age >= 2 && p.Age <= 7)
    .Join(cities.Where(c => c.Name.StartsWith("A")),
        p => p.CityId,
        c => c.Id,
        (p, c) => new { p.Name, p.Age, City = c.Name });
Console.WriteLine();
foreach (var x in task8)
    Console.WriteLine($"{x.Name}, Age: {x.Age}, City: {x.City}");


Console.WriteLine("------------------------------------7");
var t = people
    .GroupBy(p => p.CityId)
    .OrderByDescending(g => g.Count())
    .Select(g => cities.First(c => c.Id == g.Key))
    .First();
Console.WriteLine( t.Name);    


    
    
    
   
   