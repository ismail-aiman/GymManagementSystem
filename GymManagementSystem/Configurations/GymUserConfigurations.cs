using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("nvarchar(50)");
            builder.Property(U => U.Email).HasColumnType("nvarchar(100)");
            builder.Property(U => U.Phone).HasColumnType("nvarchar(11)");

            builder.ComplexProperty(U=>U.Address);

            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();

            builder.ToTable(X=>
            {
                X.HasCheckConstraint("ck_EmailConstraints", "Email like '_%@_%._%'");
                X.HasCheckConstraint("ck_PhoneConstraints", "Len(Phone) = 11 And (Phone LIKE '010%'or phone like '011%' or phone like '012%' or phone like '015%' )");
            });
        }
    }
}
