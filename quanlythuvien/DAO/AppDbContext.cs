using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using quanlythuvien.Entities;

namespace DAO
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanDetail> LoanDetails { get; set; }
        public DbSet<Return> Returns { get; set; }
        public DbSet<ReturnDetail> ReturnDetails { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Author> Authors { get; set; }
        private const string ConnectionString = "Server=localhost;Port=3306;Database=quanlythuvien;User=root;Password=rootpassword123;";
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    ConnectionString,
                    ServerVersion.AutoDetect(ConnectionString),
                    mySqlOptions =>
                    {
                        mySqlOptions.EnableRetryOnFailure(0);
                    });
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasOne(b => b.Category).WithMany(c => c.Books).HasForeignKey(b => b.CategoryId);
                entity.HasOne(b => b.Publisher).WithMany(c => c.Books).HasForeignKey(b => b.PublisherId);
                entity.HasOne(b => b.Author).WithMany(c => c.Books).HasForeignKey(b => b.AuthorId);
            });

            modelBuilder.Entity<ReturnDetail>(entity =>
            {
                entity.HasOne(b => b.Book).WithMany().HasForeignKey(b => b.BookId);
                entity.HasOne(b => b.Return).WithMany(c => c.ReturnDetails).HasForeignKey(b => b.ReturnId);
            });

            modelBuilder.Entity<Return>(entity =>
            {
                entity.HasOne(b => b.Loan).WithOne(c => c.Return).HasForeignKey<Return>(b => b.LoanId);
            });

            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(b => b.Loan).WithMany(c => c.LoanDetails).HasForeignKey(c => c.LoanId);
                entity.HasOne(b => b.Book).WithMany().HasForeignKey(c => c.BookId);
            });

            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasOne(b => b.Member).WithMany(c => c.Loans).HasForeignKey(c => c.MemberId);
            });

            modelBuilder.Entity<Fine>(entity =>
            {
                entity.HasOne(c => c.ReturnDetail).WithOne().HasForeignKey<Fine>(c => c.ReturnDetailId);
            });

            modelBuilder.Entity<Author>(entity =>
            {
                entity.Property(x => x.BirthDate).HasColumnType("date");
            });

            modelBuilder.Entity<Member>(entity =>
            {
                entity.Property(x => x.BirthDate).HasColumnType("date");
                entity.Property(x => x.RegistrationDate).HasColumnType("date");
                entity.Property(x => x.ExpiryDate).HasColumnType("date");
            });
        }
    }
}