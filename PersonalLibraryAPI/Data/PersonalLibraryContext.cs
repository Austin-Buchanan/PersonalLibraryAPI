using Microsoft.EntityFrameworkCore;
using PersonalLibraryAPI.Entities;

namespace PersonalLibraryAPI.Data
{
    public class PersonalLibraryContext : DbContext
    {
        public PersonalLibraryContext(DbContextOptions<PersonalLibraryContext> options) : base(options) { }   
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
