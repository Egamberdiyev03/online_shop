using Application.Interfaces.RabbitMQ;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Services.RabbitMq
{
    public class RabbitMqEmailQueue : IEmailQueue
    {
        public const string QueueName = "email_queue_otp";
        private readonly IConfiguration _config;
        public RabbitMqEmailQueue(IConfiguration config)
        {
            _config = config;
        }

        public async Task PublishAsync(EmailMessage message)
        {
            var factory = new ConnectionFactory
            {
                HostName = _config["RabbitMq:Host"]!,
                UserName = _config["RabbitMq:Username"]!,
                Password = _config["RabbitMq:Password"]!
            };

            await using var connection = await factory.CreateConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

            var body = JsonSerializer.SerializeToUtf8Bytes(message);

            await channel.BasicPublishAsync(
             exchange: "",
             routingKey: QueueName,
             mandatory: true,
             basicProperties: new BasicProperties { Persistent = true },
             body: body);
        }
    }
}
