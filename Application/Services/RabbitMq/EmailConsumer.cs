using Application.Interfaces;
using Application.Interfaces.RabbitMQ;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace Application.Services.RabbitMq
{
    public class EmailConsumer : BackgroundService
    {
        private readonly IConfiguration _config;
        private readonly IServiceScopeFactory _scope;
        public EmailConsumer(IConfiguration config,IServiceScopeFactory scope)
        {
            _config = config;
            _scope = scope;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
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
            queue: RabbitMqEmailQueue.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);


            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                try
                {
                    // bytedan obyektga
                    var message = JsonSerializer.Deserialize<EmailMessage>(ea.Body.Span)!;

                    // IEmailService'ni scope ichidan olamiz
                    using var scope = _scope.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    await emailService.SendOtpCodeAsync(message.Email, message.Code);

                    // "bajardim, o'chiraver"
                    await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email ketmadi: {ex.Message}");
                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
                }
            };

            await channel.BasicConsumeAsync(RabbitMqEmailQueue.QueueName, autoAck: false,
                consumer: consumer, cancellationToken: stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
