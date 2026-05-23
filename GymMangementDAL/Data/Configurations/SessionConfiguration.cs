using GymMangementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementDAL.Data.Configurations
{
    internal class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("SessionCapacityCheck", "Capacity BETWEEN 1 AND 25");
                Tb.HasCheckConstraint("SessionDatesCheck", "EndDate > StartDate");
            });
            builder.HasOne(S => S.SessionCategory)
                   .WithMany(C => C.Sessions)
                   .HasForeignKey(S => S.CategoryId);

            builder.HasOne(S => S.Trainer)
                   .WithMany(T => T.Sessions)
                   .HasForeignKey(S => S.TrainerId);
        }
    }
}
