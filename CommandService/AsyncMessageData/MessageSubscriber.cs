using System.Text;
using CommandService.EventProcessing;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
#nullable disable
namespace CommandService.AsyncMessageData
{
    public class MessageSubscriber : BackgroundService
    {
        private readonly IConfiguration _config;
        private readonly IEventProcessor _eventProcessor;
        private IConnection _connection;
        private IChannel _channel;
        private string _queueName;

        public MessageSubscriber(
            IConfiguration config,
            IEventProcessor eventProcessor)
        {
            _config = config;
            _eventProcessor = eventProcessor;
        }
        private async Task InitializeAsync()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _config["RabbitMQHost"],
                Port = int.Parse(_config["RabbitMQPort"]),
                UserName = _config["RabbitMQUser"],
                Password = _config["RabbitMQPassword"]
            };
            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();
            await _channel.ExchangeDeclareAsync(exchange: "trigger", type: ExchangeType.Fanout);
            _queueName = (await _channel.QueueDeclareAsync()).QueueName;
            await _channel.QueueBindAsync(queue: _queueName,
                exchange: "trigger",
                routingKey: "");
            Console.WriteLine($"--> Listening on the Message Bus for Commands on queue {_queueName}");
            _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdownAsync;
        }

        private async Task RabbitMQ_ConnectionShutdownAsync(object sender, ShutdownEventArgs e)
        {
            Console.WriteLine("--> RabbitMQ Connection Shutdown");
        }
        public async Task DisposeAsync()
        {
            if (_channel.IsOpen)
            {
                await _channel.CloseAsync();
                await _connection.CloseAsync();
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            stoppingToken.ThrowIfCancellationRequested();
            if(_channel == null || _channel.IsClosed)
            {
                await InitializeAsync();
            }

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (ModuleHandle, ea) =>
            {
                Console.WriteLine("--> Event Received!");
                var body = ea.Body;
                var notificationMessage = Encoding.UTF8.GetString(body.ToArray());
		Console.WriteLine("----> Sending to EVENT PROCESSOR <----");
                await _eventProcessor.ProcessEvent(notificationMessage);
		Console.WriteLine("-------> After Event Processing <-------");
            };
            // this order matters, we need to start consuming before we can receive messages
            await _channel!.BasicConsumeAsync(queue: _queueName, autoAck: true, consumer: consumer);
            
        }

    }
}