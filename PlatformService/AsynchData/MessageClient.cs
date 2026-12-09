
using PlatformService.Dtos;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace PlatformService.AsyncData
{
    public class MessageClient : IMessageClient
    {
        private readonly IConfiguration _configuration;

        private IConnection? _connection;
        private IChannel? _channel;

        private readonly SemaphoreSlim _initLock = new(1, 1);
        private readonly SemaphoreSlim _publishLock = new(1, 1);

        public MessageClient(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task InitializeAsync()
        {
            await _initLock.WaitAsync();

            try
            {
                if (_connection is { IsOpen: true } &&
                    _channel is { IsOpen: true })
                {
                    return;
                }

                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQHost"]!,
                    Port = int.Parse(_configuration["RabbitMQPort"]!),
                    UserName = _configuration["RabbitMQUser"] ?? "admin",
                    Password = _configuration["RabbitMQPassword"] ?? "admin"
                };

                Console.WriteLine("--> Initializing RabbitMQ connection...");

                _connection = await factory.CreateConnectionAsync();

                _connection.ConnectionShutdownAsync +=
                    RabbitMQ_ConnectionShutdown;

                _channel = await _connection.CreateChannelAsync();

                await _channel.ExchangeDeclareAsync(
                    exchange: "trigger",
                    type: ExchangeType.Fanout,
                    durable: false,
                    autoDelete: false);

                Console.WriteLine("--> RabbitMQ connection established");
            }
            finally
            {
                _initLock.Release();
            }
        }

        private Task RabbitMQ_ConnectionShutdown(
            object sender,
            ShutdownEventArgs args)
        {
            Console.WriteLine("--> RabbitMQ connection shutdown");

            return Task.CompletedTask;
        }

        public async Task PublishNewPlatform(
            PlatformPublishedDto platformPublishedDto)
        {
            await InitializeAsync();

            await _publishLock.WaitAsync();

            try
            {
                if (_channel is not { IsOpen: true })
                {
                    Console.WriteLine("--> RabbitMQ channel is not open");
                    return;
                }

                var message = JsonSerializer.Serialize(
                    platformPublishedDto);

                var body = Encoding.UTF8.GetBytes(message);

                Console.WriteLine($"--> Sending message: {message}");

                await _channel.BasicPublishAsync(
                    exchange: "trigger",
                    routingKey: "",
                    mandatory: false,
                    basicProperties: new BasicProperties(),
                    body: body);

                Console.WriteLine("--> Message published successfully");
            }
            finally
            {
                _publishLock.Release();
            }
        }

        public async Task Dispose()
        {
            await _initLock.WaitAsync();

            try
            {
                if (_channel is not null)
                {
                    await _channel.DisposeAsync();
                    _channel = null;
                }

                if (_connection is not null)
                {
                    await _connection.DisposeAsync();
                    _connection = null;
                }

                Console.WriteLine("--> RabbitMQ connection closed");
            }
            finally
            {
                _initLock.Release();
            }
        }
    }
}
