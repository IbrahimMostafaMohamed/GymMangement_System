using GymMangementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementDAL.Data.Configurations
{
    //internal class HealthRecordConfiguration : IEntityTypeConfiguration<HealthRecord>
    //{
        //public void Configure(EntityTypeBuilder<HealthRecord> builder)
        //{
            //builder.ToTable("Members")
            //       .HasKey(H => H.Id);

            //builder.HasOne<Member>()
            //       .WithOne(M => M.HealthRecord)
            //       .HasForeignKey<HealthRecord>(H => H.Id)
            //       .OnDelete(DeleteBehavior.Restrict);

            //builder.Ignore(H => H.CreatedAt);

        //}
    //}
}
