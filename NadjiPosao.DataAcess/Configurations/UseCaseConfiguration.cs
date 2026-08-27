using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.DataAcess.Configurations
{
    public class UseCaseConfiguration : EntityConfiguration<UseCase>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<UseCase> builder)
        {
            
        }
    }
}
