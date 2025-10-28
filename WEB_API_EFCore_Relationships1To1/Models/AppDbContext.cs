using Microsoft.EntityFrameworkCore;

namespace WEB_API_EFCore_Relationships1To1.Models
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Person> Persons {  get; set; }

        public DbSet<Passport>Passports { get; set; }

        public  void  onModelCreating(ModelBuilder modelBuilder) {

            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Person>()
               .HasOne(p => p.Passport)
               .WithOne(ps => ps.Person)
               .HasForeignKey<Passport>(ps => ps.PersonId);
        }
    }
}
