using BookstorePro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookstorePro.Data
{
    public class BookstoreDbContext : IdentityDbContext<AppUser>
    {
        public BookstoreDbContext(DbContextOptions<BookstoreDbContext> options)
            : base(options)
        {
        }

        // DbSet lar
        public DbSet<Book> Books { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityRole>()
                .Property(r => r.ConcurrencyStamp)
                .HasColumnType("TEXT");

            builder.Entity<AppUser>()
                .Property(u => u.ConcurrencyStamp)
                .HasColumnType("TEXT");

            builder.Entity<IdentityUserToken<string>>()
                .Property(t => t.Value)
                .HasColumnType("TEXT");

            builder.Entity<IdentityUserLogin<string>>()
                .Property(l => l.ProviderDisplayName)
                .HasColumnType("TEXT");

            builder.Entity<IdentityRoleClaim<string>>()
                .Property(rc => rc.ClaimValue)
                .HasColumnType("TEXT");

            builder.Entity<IdentityUserClaim<string>>()
                .Property(uc => uc.ClaimValue)
                .HasColumnType("TEXT");

            builder.Entity<Book>(entity =>
            {
                entity.HasIndex(b => b.ISBN).IsUnique();
                entity.HasIndex(b => b.Title);
                entity.HasIndex(b => b.Author);
                entity.HasIndex(b => b.Section);
                entity.HasIndex(b => b.Shelf);
                entity.HasIndex(b => new { b.Section, b.Shelf, b.Row });
            });


            builder.Entity<Sale>(entity =>
            {
                entity.HasOne(s => s.Book)
                      .WithMany(b => b.Sales)
                      .HasForeignKey(s => s.BookId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(s => s.SaleDate);
                entity.HasIndex(s => s.IsCancelled);
            });


            builder.Entity<Book>().Property(b => b.Price).HasColumnType("decimal(18,2)");
            builder.Entity<Book>().Property(b => b.CostPrice).HasColumnType("decimal(18,2)");
            builder.Entity<Sale>().Property(s => s.UnitPrice).HasColumnType("decimal(18,2)");
            builder.Entity<Sale>().Property(s => s.TotalPrice).HasColumnType("decimal(18,2)");
        }
    }
}