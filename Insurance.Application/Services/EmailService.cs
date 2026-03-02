using Insurance.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance.Application.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            // For demo only
            await Task.CompletedTask;
            Console.WriteLine($"Email Sent To: {to}");
        }
    }
}
