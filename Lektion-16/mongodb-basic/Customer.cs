using DnsClient.Protocol;
using MongoDB.Bson;

namespace mongodb_basic;

public class Customer
{
    public ObjectId Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public Address? Address { get; set; }
}
