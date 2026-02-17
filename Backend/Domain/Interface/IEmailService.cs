using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interface
{
    public interface IEmailService
    {
        Task<bool> SendCodeAsync(string toEmail, string code);
    }
}
