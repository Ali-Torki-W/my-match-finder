using api.DTOs;
using MongoDB.Driver;

namespace api.Interfaces;

public interface IAccountRepository
{
    public Task<LoggedInDto?> RegisterAsync(RegisterDto userInput, CancellationToken ct);
    public Task<LoggedInDto?> LoginAsync(LoginDto userInput, CancellationToken ct);
    public Task<DeleteResult?> DeleteByIdAsync(string userId, CancellationToken ct);
    public Task<LoggedInDto?> ReloadLoggedInUserAsync(string userId, string token, CancellationToken ct);
    public Task<UpdateResult?> UpdateLastActive(string userId, CancellationToken ct);
}