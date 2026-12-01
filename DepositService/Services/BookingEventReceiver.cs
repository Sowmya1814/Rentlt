
using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace DepositService.Services
{
    public class BookingEventReceiver : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingEventReceiver> _logger;

        public BookingEventReceiver(
            IConfiguration configuration,
            ILogger<BookingEventReceiver> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var connection =
                _configuration["ServiceBus:ConnectionString"];

            if (string.IsNullOrWhiteSpace(connection))
            {
                _logger.LogWarning(
                    "Service Bus receiver disabled: connection not configured.");
                return;
            }

            await using var client =
                new ServiceBusClient(connection);

            await using var processor =
                client.CreateProcessor(
                    "booking-created",
                    new ServiceBusProcessorOptions
                    {
                        AutoCompleteMessages = false,
                        MaxConcurrentCalls = 1
                    });

            processor.ProcessMessageAsync += async args =>
            {
                using var data =
                    JsonDocument.Parse(args.Message.Body.ToString());

                var bookingId = data.RootElement
                    .GetProperty("BookingId").GetInt32();

                _logger.LogInformation(
                    "Booking event received. Booking ID: {Id}",
                    bookingId);

                await args.CompleteMessageAsync(args.Message);
            };

            processor.ProcessErrorAsync += args =>
            {
                _logger.LogError(
                    args.Exception,
                    "Service Bus processing error");

                return Task.CompletedTask;
            };

            await processor.StartProcessingAsync(stoppingToken);

            try
            {
                await Task.Delay(
                    Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
            }
            finally
            {
                await processor.StopProcessingAsync();
            }
        }
    }
}
