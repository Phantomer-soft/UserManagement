using Microsoft.EntityFrameworkCore;
using UserManagement.Models;

namespace UserManagement.DataAccess
{
    public class AppDbContext : DbContext
    {        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=serafettin\\sqlexpress;Database=UserManagement;trust server certificate=true;trusted_connection=true");   
        }
        public DbSet<User> Users { get; set; }
        public DbSet<DeletedUser> DeletedUsers { get; set; }
        
    }
}
