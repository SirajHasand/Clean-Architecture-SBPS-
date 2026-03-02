// Elyas Bromand - I add interfaces for repositories in this file.

using System.Reflection.Metadata;
using Sbps.Domain.Entities;

namespace Sbps.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task AddAsync(User user);
        Task<List<User>> GetAllAsync();
    }    
}
