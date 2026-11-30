using System.Diagnostics;

namespace ParallelAsyncDemo.Ministerie;

public class Ministerie
{
    public void RunRustigeDag()
    {
        var ambtenaar = new Ambtenaar() { Naam = "Karel" };
        var stopwatch = new Stopwatch();

        stopwatch.Start();
        ambtenaar.DrinkKoffie();
        ambtenaar.VerrichtKleineTaak(1);
        ambtenaar.DrinkKoffie();
        ambtenaar.VerrichtKleineTaak(2);
        ambtenaar.DrinkKoffie();
        stopwatch.Stop();

        PrintVerstrekenTijd(stopwatch);
    }
    
        public void RunDrukkeDag()
        {
            var ambtenaar = new Ambtenaar() { Naam = "Karel" };
            var stopwatch = new Stopwatch();

            stopwatch.Start();
            ambtenaar.VerrichtKleineTaak(1);
            ambtenaar.VerrichtGroteTaak(2);
            ambtenaar.VerrichtKleineTaak(3);
            stopwatch.Stop();

            PrintVerstrekenTijd(stopwatch);
        }
    
        public void RunDrukkeDagBaasTerug()
        {
            var chef = new Baas() {Naam = "Bernard"};
            var ambtenaar = new Ambtenaar() { Naam = "Karel", Baas = chef};
            var stopwatch = new Stopwatch();

            stopwatch.Start();
            ambtenaar.VerrichtKleineTaak(1);
            ambtenaar.VraagToestemming(2);
            ambtenaar.VerrichtGroteTaak(2);
            ambtenaar.VerrichtKleineTaak(3);
            stopwatch.Stop();

            PrintVerstrekenTijd(stopwatch);
        }
        
        public async Task RunDrukkeDagBaasTerugAsync()
        {
            var chef = new Baas() {Naam = "Bernard"};
            var ambtenaar = new Ambtenaar() { Naam = "Karel", Baas = chef};
            var stopwatch = new Stopwatch();

            stopwatch.Start();
            var wachtendeToestemming = ambtenaar.VraagToestemmingAsync(2);
            var wachtendeToestemming2 = ambtenaar.VraagToestemmingAsync(7);
            ambtenaar.VerrichtKleineTaak(1); 
            ambtenaar.VerrichtKleineTaak(3); 
            await wachtendeToestemming; 
            ambtenaar.VerrichtGroteTaak(2);
            stopwatch.Stop();

            PrintVerstrekenTijd(stopwatch);
        }
    
    private static void PrintVerstrekenTijd(Stopwatch stopwatch)
    {
        Console.WriteLine($"Het scenario duurde {stopwatch.ElapsedMilliseconds}ms");
    }
}