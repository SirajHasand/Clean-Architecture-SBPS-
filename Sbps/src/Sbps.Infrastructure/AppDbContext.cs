using Microsoft.EntityFrameworkCore;
using Sbps.Domain.Entities;

namespace Sbps.Infrastructure.Persistence;
public class AppDbContext : DbContext
{
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
        public DbSet<User> Users => Set<User>();
}
