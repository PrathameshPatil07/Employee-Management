using Employee_Task_Api.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<QualificationList> QualificationLists { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Country → State
            modelBuilder.Entity<State>()
                .HasOne(s => s.Country)
                .WithMany(c => c.States)
                .HasForeignKey(s => s.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 State → City
            modelBuilder.Entity<City>()
                .HasOne(c => c.State)
                .WithMany(s => s.Cities)
                .HasForeignKey(c => c.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Employee → Country
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Country)
                .WithMany()
                .HasForeignKey(e => e.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Employee → State
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.State)
                .WithMany()
                .HasForeignKey(e => e.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Employee → City
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.City)
                .WithMany()
                .HasForeignKey(e => e.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Employee → Qualification (One-to-Many)
            modelBuilder.Entity<Qualification>()
                .HasOne(q => q.Employee)
                .WithMany(e => e.Qualifications)
                .HasForeignKey(q => q.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Qualification → QualificationList (One-to-Many)
            modelBuilder.Entity<Qualification>()
                .HasOne(q => q.QualificationList)
                .WithMany(ql => ql.Qualifications)
                .HasForeignKey(q => q.QualificationListId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ Precision fix for decimal Percentage
            modelBuilder.Entity<Qualification>()
                .Property(q => q.Percentage)
                .HasPrecision(5, 2);
        }
    }
}


