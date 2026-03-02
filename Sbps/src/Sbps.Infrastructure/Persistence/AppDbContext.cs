using Microsoft.EntityFrameworkCore;
using Sbps.Domain.Entities;

namespace Sbps.Infrastructure.Persistence;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}
