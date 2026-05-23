using GymMangementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Data.Configurations
{
    internal class MemberConfiguration : GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(X => X.CreatedAt)
                   .HasColumnName("JoinDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.OwnsOne(m => m.HealthRecord, hr =>
            {
                hr.Ignore(h => h.Id);
                hr.Ignore(h => h.CreatedAt);

                hr.Property(h => h.Height).HasColumnType("decimal(18,2)");
                hr.Property(h => h.Weight).HasColumnType("decimal(18,2)");

                hr.WithOwner();
            });
            base.Configure(builder);
        }
    }
}
