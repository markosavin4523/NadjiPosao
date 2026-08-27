using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.DataAcess.Configurations
{
    public class JobPositionConfiguration : EntityConfiguration<JobPosition>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<JobPosition> builder)
        {
            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.HasIndex(c => c.UserId);
            builder.HasIndex(c => c.CreatedAt);
            builder.HasIndex(c => c.CategoryId);

            builder.Property(x => x.IsActive).HasDefaultValue(true);

            builder.HasMany(x => x.JobApplications)
                .WithOne(x => x.JobPosition)
                .HasForeignKey(x => x.JobPositionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.SavedPositions)
                .WithOne(x => x.JobPosition)
                .HasForeignKey(x => x.JobPositionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
