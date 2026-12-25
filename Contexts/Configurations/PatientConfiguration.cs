using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Contexts.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(x => x.FullName).IsRequired()
                                            .HasMaxLength(100);
            builder.Property(x => x.Phone).IsRequired()
                                            .HasMaxLength(20);
            builder.HasIndex(x=>x.Phone).IsUnique();

            builder.Property(x => x.Email).HasMaxLength(100);

            builder.Property(x => x.DOB).IsRequired();
    
            builder.Property(x => x.Gender).HasConversion<string>().IsRequired();
        }
    }
}
