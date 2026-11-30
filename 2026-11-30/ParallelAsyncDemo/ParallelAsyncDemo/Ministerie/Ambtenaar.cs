namespace ParallelAsyncDemo.Ministerie;

public class Ambtenaar
{
    public string Naam { get; set; }
    public Baas Baas { get; set; }

    public void VerrichtKleineTaak(int id)
    {
        Thread.Sleep(100);
        Console.WriteLine($"{Naam} verrichte kleine taak {id}");
    }

    public void VerrichtGroteTaak(int id)
    {
        Thread.Sleep(250);
        Console.WriteLine($"{Naam} verrichte grote taak {id}");
    }

    public void DrinkKoffie()
    {
        Thread.Sleep(50);
        Console.WriteLine($"{Naam} dronk een koffie");
    }
    
    public void VraagToestemming(int id)
    {
        Console.WriteLine($"{Naam} vraagt toestemming voor taak {id}");
        Baas.GeefToestemming(id);
    }
    
    public Task VraagToestemmingAsync(int id)
    {
        Console.WriteLine(
            $"{Naam} vraagt toestemming voor taak {id} aan {Baas.Naam}");
        return Baas.GeefToestemmingAsync(id);
    }
}

public class Baas : Ambtenaar
{
    public void GeefToestemming(int taakId)
    {
        Thread.Sleep(125);
        Console.WriteLine($"{Naam} geeft toestemming voor taak {taakId}");
    }
    
    public async Task GeefToestemmingAsync(int id)
    {
        await Task.Delay(125);
        Console.WriteLine(
            $"Chef {Naam} geeft toestemming voor taak {id}");
    }
}