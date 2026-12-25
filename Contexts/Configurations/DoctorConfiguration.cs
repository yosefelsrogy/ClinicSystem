using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Contexts.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(m => m.FullName).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(m => m.Phone).IsUnique();
            builder.Property(m => m.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(m => m.Email).IsUnique();
            builder.Property(m => m.Title).HasConversion<string>().HasMaxLength(20);
            builder.HasOne(x => x.clinic)
                    .WithMany(c => c.Doctors)
                    .HasForeignKey(a => a.ClinicId)
                    .OnDelete(DeleteBehavior.Restrict);
                
        }
    }
}
