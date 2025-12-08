using future.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace future.data
{
    public class ApplicationDbContext:DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<TaskItem> TaskItems { get; set; }
            
    }

}
