using DnsClient.Protocol;
using MongoDB.Driver;
using mongodb_basic;

// 1. Skapa anslutningssträng 
var connectionString = "mongodb://localhost:27017";
var client = new MongoClient(connectionString);
var collection = client.GetDatabase("db-basic").GetCollection<Customer>("customers");

var customer = new Customer()
{
    FirstName = "Nisse",
    LastName = "Trisse",
    Email = "nisse.trisse@tomte.com",
    Address = new()
    {
        AddressLine = "Tomtegränd 1",
        PostalCode = "111 22",
        City = "Nordpolen"
    }
};


collection.InsertOne(customer);

var filter = Builders<Customer>.Filter.Empty;



var result = collection.Find(filter).ToList();

foreach (var item in result)
{
    System.Console.WriteLine($"{item.FirstName} {item.LastName}");
}