using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Extension
{
    public static class DateTimeExtension
    {
        public static int ToAge(this DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }
}
