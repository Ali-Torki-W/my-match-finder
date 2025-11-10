using System.Drawing;
using api.DTOs;
using api.Interfaces;
using api.Models;
using api.Services;
using api.Settings;
using AspNetCore.Identity.MongoDbCore.Models;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;

namespace api.Repositories;

public class AccountRepository : IAccountRepository
{
    #region DI for MongoDB
    private readonly IMongoCollection<AppUser> _collection;
    private readonly ITokenService _tokenService;

    // Dependency Injection
    public AccountRepository(IMongoClient client, IMongoDbSettings dbSettings, ITokenService tokenService)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");

        _tokenService = tokenService;
    }
    #endregion

    public async Task<LoggedInDto?> RegisterAsync(RegisterDto userInput, CancellationToken ct)
    {
        AppUser existingUser = await _collection
        .Find<AppUser>(doc => doc.Email == userInput.Email).FirstOrDefaultAsync(ct);

        if (existingUser is not null)
            return null; // Yes it's a little bit ugly and I personally prefer => return conflict(email is already exist)

        AppUser appUser = Mappers.ConvertRegisterDtoToAppUser(userInput);

        await _collection.InsertOneAsync(appUser, null, ct);

        string? token = _tokenService.CreateToken(appUser, ct);

        return Mappers.ConvertAppUserToLoggedInDto(appUser, token);
    }

    public async Task<LoggedInDto?> LoginAsync(LoginDto userInput, CancellationToken ct)
    {
        AppUser user = await _collection
        .Find<AppUser>(doc => doc.Email == userInput.Email).FirstOrDefaultAsync(ct);

        if (user is null)
            return null; // Now it's acceptable

        string? token = _tokenService.CreateToken(user, ct);

        return Mappers.ConvertAppUserToLoggedInDto(user, token);
    }

    [Authorize]
    public async Task<DeleteResult?> DeleteByIdAsync(string userId, CancellationToken cancellationToken)
    {
        AppUser appUser = await _collection.Find<AppUser>(doc => doc.Id == userId).FirstOrDefaultAsync(cancellationToken);

        if (appUser is null)
        {
            return null;
        }

        return await _collection.DeleteOneAsync<AppUser>(doc => doc.Id == userId, cancellationToken);
    }

    public async Task<LoggedInDto?> ReloadLoggedInUserAsync(string userId, string token, CancellationToken cancellationToken)
    {
        AppUser? appUser = await _collection.Find<AppUser>(doc => doc.Id == userId).FirstOrDefaultAsync(cancellationToken);

        if (appUser is null)
            return null;

        return Mappers.ConvertAppUserToLoggedInDto(appUser, token);
    }

    public async Task<UpdateResult?> UpdateLastActive(string userId, CancellationToken cancellationToken)
    {
        if (userId is null) return null;

        UpdateDefinition<AppUser> updateUserLastActive = Builders<AppUser>.Update.
            Set(appUser => appUser.LastActive, DateTime.UtcNow);

        return await _collection.UpdateOneAsync(doc => doc.Id == userId, updateUserLastActive, null, cancellationToken);
    }
}