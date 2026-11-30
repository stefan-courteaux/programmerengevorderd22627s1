using ParallelAsyncDemo.Ministerie;
using ParallelAsyncDemo.Patisserie;

Console.WriteLine("Hello, World!");

/*
var bakkerij = new Bakkerij();
bakkerij.RunSingle();
Console.WriteLine(new string('-', 50));
bakkerij.RunSequential();
Console.WriteLine(new string('-', 50));
bakkerij.RunParallel();
*/

var ministerie = new Ministerie();
ministerie.RunRustigeDag();
Console.WriteLine(new string('-', 50));
ministerie.RunDrukkeDag();
Console.WriteLine(new string('-', 50));
ministerie.RunDrukkeDagBaasTerug();
Console.WriteLine(new string('-', 50));
await ministerie.RunDrukkeDagBaasTerugAsync();
