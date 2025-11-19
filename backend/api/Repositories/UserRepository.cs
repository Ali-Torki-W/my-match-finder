// using api.DTOs;
// using api.Interfaces;
// using api.Models;
// using MongoDB.Driver;

// namespace api.Repositories;

// public class UserRepositry : IUserRepository
// {
//     public Task<UpdateResult?> DeletePhotoAsync(string userId, string? urlIn, CancellationToken cancellationToken)
//     {
//     }

//     public Task<AppUser?> GetByIdAsync(string userId, CancellationToken cancellationToken)
//     {
//     }

//     public Task<UpdateResult?> SetMainPhotoAsync(string userId, string photoUrlIn, CancellationToken cancellationToken)
//     {
//     }

//     public Task<UpdateResult> UpdateByIdAsync(string userId, UserUpdateDto userInput, CancellationToken cancellationToken)
//     {
//     }

//     public Task<Photo?> UploadPhotoAsync(IFormFile file, string userId, CancellationToken cancellationToken)
//     {
//     }
// }