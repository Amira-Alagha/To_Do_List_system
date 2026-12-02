using Microsoft.EntityFrameworkCore;
using To_Do_lList_System.Models;
namespace To_Do_lList_System.DataAccess

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public ApplicationDbContext()
        {
        }
        public DbSet<Models.Task> Tasks { get; set; } = default!;
        public DbSet<Models.User> Users { get; set; } = default!;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=ToDoListDb;Trusted_Connection=True; TrustServerCertificate =True ;  ");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new Configuration.UserEntityType());
            modelBuilder.ApplyConfiguration(new Configuration.TaskEntityType());
        }

    }
}
