using Gym_Project.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Project.Contexts.Configrations
{
    public class GymUserConfigrations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);
            builder.Property(x => x.PhoneNumber)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);
            builder.Property(x => x.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);
            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GymUser_EmailCheck", "Email Like '_%@_%.com'");
                T.HasCheckConstraint("GymUser_PhoneNumberCheck" , "LEN(PhoneNumber) = 11 And (PhoneNumber like '010%' OR PhoneNumber like '011%' OR PhoneNumber like '012%' OR PhoneNumber like '015%')");
            });

        }
    }
}
