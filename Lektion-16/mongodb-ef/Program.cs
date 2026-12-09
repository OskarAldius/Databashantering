using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using mongodb_ef.Data;
using mongodb_ef.Entities;

var serviceCollection = new ServiceCollection();
serviceCollection.AddSingleton<IMongoClient>(
    new MongoClient("mongodb://localhost:27017")
);

serviceCollection.AddDbContext<TomteContext>((serviceProvider, options) =>
{
    var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
    options.UseMongoDB(mongoClient, "db-ef");
});

using var app = serviceCollection.BuildServiceProvider();
using var scope = app.CreateScope();

var db = scope.ServiceProvider.GetRequiredService<TomteContext>();

var customer = new Customer()
{
    FirstName = "Nisse",
    LastName = "Trisse",
    Email = "nisse.trisse@tomteland.com",
    Address = new()
    {
        AddressLine = "Tomtegränd 1",
        PostalCode = "111 22",
        City = "Nordpolen"
    }
};

db.Customers.Add(customer);
db.SaveChanges();

var customers = db.Customers.ToList();

foreach (var nisse in customers)
{
    System.Console.WriteLine($"{nisse.FirstName} {nisse.LastName}");
}