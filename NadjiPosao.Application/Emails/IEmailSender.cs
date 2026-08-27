using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Emails
{
    public interface IEmailSender
    {
        void SendEmail(string recipient, string subject, string htmlContent);
    }
}
