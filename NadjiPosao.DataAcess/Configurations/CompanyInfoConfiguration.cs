using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.DataAcess.Configurations
{
    public class CompanyInfoConfiguration : EntityConfiguration<CompanyInfo>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<CompanyInfo> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.HasIndex(c => c.CityId);
            builder.HasIndex(c => c.UserId);

            builder.HasOne(x => x.City)
                .WithMany(x => x.CompanyInfos)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        }
   
    }
}
