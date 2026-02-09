using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TCMS.Domain.Entities;

namespace TCMS.Persistence.Context.Configurations;

internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.Property(x => x.Name)
            .HasColumnType("NVARCHAR")
            .HasMaxLength(256);

        builder.Property(x => x.Address)
            .HasColumnType("NVARCHAR")
            .HasMaxLength(256);

        builder.Property(x => x.Salary)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.Gender)
            .HasConversion<string>()
            .HasMaxLength(256);
    }
}
