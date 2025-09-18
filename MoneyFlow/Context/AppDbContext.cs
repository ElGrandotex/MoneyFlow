using Microsoft.EntityFrameworkCore;

namespace MoneyFlow.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)


        {

        }

        public DbSet<Entities.User> Users { get; set; }
        public DbSet<Entities.Transaction> Transactions { get; set; }
        public DbSet<Entities.Service> Services { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Entities.User>(e =>
            {
                e.HasKey("UserId");
                e.Property("UserId").ValueGeneratedOnAdd();
                e.HasData(
                    new Entities.User() { UserId = 1, Username = "Jhon Smith", Email = "jhon@gmail.com", Password = "12345" }
                );
            });

            modelBuilder.Entity<Entities.Service>(e =>
            {
                e.HasKey("ServiceId");
                e.Property("ServiceId").ValueGeneratedOnAdd();
                e.HasOne(e => e.User).WithMany(e => e.Services).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<Entities.Transaction>(e =>
            {
                e.HasKey("TransactionId");
                e.Property("TransactionId").ValueGeneratedOnAdd();
                e.Property("Date").HasColumnType("date");
                e.Property("TotalAmount").HasColumnType("decimal(18,2)");
                e.HasOne(e => e.Service).WithMany().HasForeignKey(e => e.ServiceId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(e => e.User).WithMany(e => e.Transactions).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
