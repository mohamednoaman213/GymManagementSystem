using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)

               .HasDefaultValueSql("GetDate()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Ck_Capacity", "[Capacity] between 1 and 25");
                t.HasCheckConstraint("Ck_End And Start", "[EndDate]>[StartDate]");
            }

                );
        }
    }
}