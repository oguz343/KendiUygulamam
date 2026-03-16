using KendiUygulamam.Models;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Borrow> Borrows => Set<Borrow>();
    public DbSet<BookHistory> BookHistories => Set<BookHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.CategoryName)
            .IsUnique();

        modelBuilder.Entity<Author>()
            .HasIndex(a => new { a.Name, a.Surname });

        modelBuilder.Entity<Member>()
            .HasIndex(m => m.TC)
            .IsUnique();

        modelBuilder.Entity<Member>()
            .HasIndex(m => m.SchoolNumber)
            .IsUnique();

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Borrow>()
            .HasOne(b => b.Book)
            .WithMany(x => x.Borrows)
            .HasForeignKey(b => b.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Borrow>()
            .HasOne(b => b.Member)
            .WithMany(x => x.Borrows)
            .HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookHistory>()
            .HasOne(h => h.Book)
            .WithMany(x => x.BookHistories)
            .HasForeignKey(h => h.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookHistory>()
            .HasOne(h => h.Member)
            .WithMany(x => x.BookHistories)
            .HasForeignKey(h => h.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, CategoryName = "Roman" },
            new Category { Id = 2, CategoryName = "Bilim" },
            new Category { Id = 3, CategoryName = "Tarih" }
        );

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Ahmet", Surname = "Ümit" },
            new Author { Id = 2, Name = "Sabahattin", Surname = "Ali" },
            new Author { Id = 3, Name = "Yaşar", Surname = "Kemal" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, BookName = "Kürk Mantolu Madonna", CategoryId = 1, AuthorId = 2, Stock = 5 },
            new Book { Id = 2, BookName = "İnce Memed", CategoryId = 1, AuthorId = 3, Stock = 3 },
            new Book { Id = 3, BookName = "Beyoğlu Rapsodisi", CategoryId = 1, AuthorId = 1, Stock = 4 }
        );

        modelBuilder.Entity<Member>().HasData(
            new Member
            {
                Id = 1,
                Name = "Oğuzhan",
                Surname = "Yılmaz",
                TC = "12345678901",
                SchoolNumber = "1001",
                PhoneNumber = "5551112233",
                Class = "12-A"
            }
        );
    }
}