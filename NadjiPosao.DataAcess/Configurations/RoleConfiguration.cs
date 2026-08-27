using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.DataAcess.Configurations
{
    public class RoleConfiguration : EntityConfiguration<Role>
    {
      
        protected override void ConfigureEntity(EntityTypeBuilder<Role> builder)
        {
            builder.HasIndex(r => r.Name)
                .IsUnique();
            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasMany(r => r.UseCases)
                    .WithOne(r => r.Role)
                    .HasForeignKey(r => r.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
