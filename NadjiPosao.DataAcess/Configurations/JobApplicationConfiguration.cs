using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.DataAcess.Configurations
{
    public class JobApplicationConfiguration : EntityConfiguration<JobApplication>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<JobApplication> builder)
        {
            builder.Property(x => x.Message)
                 .IsRequired()
                 .HasMaxLength(1000);
            builder.Property(x => x.CvPath)
                .IsRequired()
                .HasMaxLength(1000);

            builder.HasIndex(c => c.CreatedAt);

            builder.HasOne(x => x.Status).WithMany(y => y.JobApplications).HasForeignKey(x => x.StatusId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    
    }
}
