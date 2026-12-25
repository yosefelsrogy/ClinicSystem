using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Contexts.Configurations
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(n => n.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(x => x.Name).IsUnique();
            builder.Property(n => n.Specialty).IsRequired().HasMaxLength(100);
            builder.Property(n => n.Location).IsRequired().HasMaxLength(200);
            builder.Property(n => n.Phone).IsRequired().HasMaxLength(20);

        }
    }
}
