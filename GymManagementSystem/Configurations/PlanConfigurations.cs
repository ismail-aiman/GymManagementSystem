using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p=>p.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(X=>
            
            {
                X.HasCheckConstraint("CK_DurationDaysConstraints", "DurationDays between 1 and 365");
            }
            );
        }
    }
}
