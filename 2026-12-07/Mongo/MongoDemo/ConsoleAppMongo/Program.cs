
using ConsoleAppMongo;
using MongoDB.Driver;

Console.WriteLine("Hello World!");

// Connect to MongoDB Server
var mongoClient = new MongoClient("mongodb://localhost:27017");

// Connect to MongoDB Database
const string databaseName = "pg2";
var dbExists = mongoClient.ListDatabaseNames().ToList().Contains(databaseName);
if(!dbExists)
    throw new Exception($"Database '{databaseName}' not found");
var database = mongoClient.GetDatabase(databaseName);
Console.WriteLine("Connected to database " + database.DatabaseNamespace);

// Obtain handle to collection
const string collectionName = "testcollection";
var collectionExists = database.ListCollectionNames().ToList().Contains(collectionName);
if(!collectionExists)
    throw new Exception($"Collection '{collectionName}' not found");
var coll = database.GetCollection<DemoModel>(collectionName);
Console.WriteLine("Obtained handle to collection " + coll.CollectionNamespace);
/*
var toCreate = new DemoModel
{
    MijnVeldText = "Tekst",
    MijnVeldNumber = 4.2,
    MijnVeldBool = true,
    MijnVeldLeeg = null,
    MijnVeldArrayInts = [1, 2, 3],
    MijnVeldObject = new DemoModelObjectProp
    {
        MijnObjectVeld = "Hallo"
    }
};

coll.InsertOne(toCreate);
Console.WriteLine("Object inserted");

var read = coll.Find(d => d.MijnVeldText == "Tekst").First();
Console.WriteLine($"Object loaded with id {read.Id}");

read.MijnVeldText = "Tekst Updated";
coll.ReplaceOne(d => d.Id == read.Id, read);
Console.WriteLine($"Object updated with id {read.Id}");

//coll.DeleteOne(d => d.Id == read.Id);
//Console.WriteLine($"Object deleted with id {read.Id}");

coll.UpdateOne( f =>
    // welk document
    f.Id == read.Id,
    // welke operatie
    Builders<DemoModel>.Update.Set( d =>
    d.MijnVeldText, "Tekst Updated with granular update"));
    
var simpleFilter = Builders<DemoModel>.Filter.Eq(d =>
    d.MijnVeldText, "Tekst Updated with granular update");

var result= coll.Find(simpleFilter).ToList();
Console.WriteLine($"Object(s) found {result.Count} documents");

var compositeFilter = Builders<DemoModel>.Filter.And(
    Builders<DemoModel>.Filter.Eq(d => d.MijnVeldText, "Tekst Updated with granular update"),
    Builders<DemoModel>.Filter.Lt(d => d.MijnVeldNumber, 100)
);

var resultComposite= coll.Find(compositeFilter).ToList();
Console.WriteLine($"Object(s) found {result.Count} documents");
*/
var nestedFilter = Builders<DemoModel>.Filter.And(
    Builders<DemoModel>.Filter.Eq(d => d.MijnVeldText, "Tekst Updated with granular update"),
    Builders<DemoModel>.Filter.Lt(d => d.MijnVeldNumber, 100),
    Builders<DemoModel>.Filter.Or(
        Builders<DemoModel>.Filter.Eq(d => d.MijnVeldArrayInts[1], 1),
        Builders<DemoModel>.Filter.Gt(d => d.MijnVeldNumber, 2)
    )
);

var resultNested= coll.Find(nestedFilter).ToList();
Console.WriteLine($"Object(s) found {resultNested.Count} documents");

