using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.RabbitMQ
{
    public interface IEmailQueue
    {
        Task PublishAsync(EmailMessage message);
    }
}
