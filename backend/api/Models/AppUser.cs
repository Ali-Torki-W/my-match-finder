using System.Runtime.InteropServices;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace api.Models;

public class AppUser
{
    [property: BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; init; }
    public string Email { get; init; } = string.Empty; // ""
    public string UserName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
    public DateOnly DateOfBirth { get; init; }
    public DateTime LastActive { get; init; }
    public string Gender { get; init; } = string.Empty;
    public string Introduction { get; init; } = string.Empty;
    public string LookingFor { get; init; } = string.Empty;
    public string Interests { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public List<Photo> Photos { get; init; } = [];
}
