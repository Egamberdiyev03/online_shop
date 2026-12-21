using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.RabbitMQ
{
    public record EmailMessage(string Email, string Code);
   
}
