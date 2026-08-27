using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.DataAcess.Configurations
{
    public class ProfileInfoConfiguration : EntityConfiguration<ProfileInfo>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<ProfileInfo> builder)
        {
            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.LastName)
               .IsRequired()
               .HasMaxLength(50);
            builder.Property(x => x.DateOfBirth)
               .IsRequired();
               
        }
    }
}
