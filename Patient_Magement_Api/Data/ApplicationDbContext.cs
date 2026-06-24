using Microsoft.EntityFrameworkCore;
using Patient_Magement_Api.Model;

namespace Patient_Magement_Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }

    public DbSet<PatientRecord> PatientRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasMany(p => p.Records)
            .WithOne(pr => pr.Patient)
            .HasForeignKey(pr => pr.PatientId);
    }
}