using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ITelegramAlertService
    {
        Task SendErrorAsync(Exception ex, string method, string path, string? userId);
    }
}
