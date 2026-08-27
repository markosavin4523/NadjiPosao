using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace NadjiPosao.Domain
{
    public class City : Entity
    {
        public string Name { get; set; }

        public virtual HashSet<CompanyInfo> CompanyInfos { get; set; } = new HashSet<CompanyInfo>();
    }
}
