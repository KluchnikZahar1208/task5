using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }
        
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Stiven King", DateOfBirth = new DateTime(1947, 9, 21) },
                new Author { Id = 2, Name = "Joan Rouling", DateOfBirth = new DateTime(1965, 7, 31) }
                );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Harry Potter and the Philosopher's Stone", AuthorId = 2, PublishedYear = 1997 },
                new Book { Id = 2, Title = "Harry Potter and the Deathly Hallows", PublishedYear = 2007, AuthorId = 2 },
                new Book { Id = 3, Title = "It", PublishedYear = 1985, AuthorId = 1 },
                new Book { Id = 4, Title = "Misery", PublishedYear = 1987, AuthorId = 1}
                );

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
