// Elyas Bromand - I implement the IUserRepository which I defined in the application layer.

using Microsoft.EntityFrameworkCore;
using Sbps.Application.Interfaces;
using Sbps.Domain.Entities;
using Sbps.Infrastructure.Persistence;



namespace Sbps.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        private readonly AppDbContext _context = context;
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

    }    
}