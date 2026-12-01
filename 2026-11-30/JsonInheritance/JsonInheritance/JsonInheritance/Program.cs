using System.Text.Json;
using JsonInheritance;

Console.WriteLine("Het leven is een wervelstorm!");

var files = Directory.GetFiles(AppContext.BaseDirectory + "SampleData");

foreach (var file in files)
{
    var materiaalString = File.ReadAllText(file);
    
    var deserializedMateriaal = JsonSerializer.Deserialize<Materiaal>(materiaalString);

    switch (deserializedMateriaal)
    {
        case Auto a:         Console.WriteLine($"Auto: {a.VermogenKw} kW"); break;
        case Laser l:        Console.WriteLine($"Laser, dodelijk: {l.IsDodelijk}"); break;
        case Vliegmachine v: Console.WriteLine($"Vliegtuig: {v.CallSign}"); break;
    }
}