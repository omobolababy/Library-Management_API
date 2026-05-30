using LibraryManagement_API.Model;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement_API.Data;
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Contact> Contacts { get; set; }
    }
