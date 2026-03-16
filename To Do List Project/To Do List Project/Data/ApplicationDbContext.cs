using Microsoft.EntityFrameworkCore;
using To_Do_List_Project.Models;

namespace To_Do_List_Project.Data {
    public class ApplicationDbContext : DbContext {
        public DbSet<Tasks> Tasks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=To-Do-List509;Integrated Security=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Tasks>().Property(e => e.Title).HasMaxLength(50);
            modelBuilder.Entity<Tasks>().Property(e => e.Description).HasMaxLength(200);
        }
    }
}
