using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Implementation.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class AllowForRoleAttribute : Attribute
    {
        public int RoleId { get; }
        public AllowForRoleAttribute(int roleId) => RoleId = roleId;
    }}
