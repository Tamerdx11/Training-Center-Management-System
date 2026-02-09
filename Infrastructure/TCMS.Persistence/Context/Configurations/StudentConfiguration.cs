using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TCMS.Domain.Entities;

namespace TCMS.Persistence.Context.Configurations;

internal class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.Property(x => x.FName)
            .HasColumnType("NVARCHAR")
            .HasMaxLength(256);

        builder.Property(x => x.LName)
            .HasColumnType("NVARCHAR")
            .HasMaxLength(256);

        builder.Property(x => x.Address)
            .HasColumnType("NVARCHAR")
            .HasMaxLength(256);

        builder.Property(x => x.Gender)
            .HasConversion<string>()
            .HasMaxLength(256);
    }
}
