using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tms.Api.Entities;

namespace Tms.Api.Configurations;

public class StudentConfiguration
    : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);

        // soft delete
        builder.HasQueryFilter(s => !s.IsDeleted);


        builder.Property(s => s.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);



            builder.Property(s => s.Version)
    .IsRowVersion();

        builder.Property(s => s.GPA)
            .IsRequired();

        builder.Property(s => s.IsActive)
            .IsRequired();

            builder.Property<DateTime>("LastUpdated")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
    
}