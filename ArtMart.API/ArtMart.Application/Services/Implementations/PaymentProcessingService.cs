using ArtMart.Application.Services.Interfaces;
using ArtMart.Domain.Enums;
using ArtMart.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ArtMart.Application.Services.Implementations
{
    public class PaymentProcessingService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PaymentProcessingService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(2); // Check every 2 minutes

        public PaymentProcessingService(IServiceProvider serviceProvider, ILogger<PaymentProcessingService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Payment Processing Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var transactionRepository = scope.ServiceProvider.GetRequiredService<ITransactionRepository>();
                    var transactionService = scope.ServiceProvider.GetRequiredService<ITransactionService>();

                    // Get completed transactions using stored procedure
                    var completedTransactions = await transactionRepository.GetCompletedTransactionsAsync();

                    foreach (var transaction in completedTransactions)
                    {
                        try
                        {
                            _logger.LogInformation("Processing completed payment for transaction {TransactionId}", transaction.TransactionId);
                            
                            var result = await transactionService.ProcessCompletedPaymentAsync(transaction.TransactionId);
                            
                            if (result.Success)
                            {
                                _logger.LogInformation("Successfully processed payment completion for transaction {TransactionId}", transaction.TransactionId);
                            }
                            else
                            {
                                _logger.LogWarning("Failed to process payment completion for transaction {TransactionId}: {Message}", 
                                    transaction.TransactionId, result.Message);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error processing payment completion for transaction {TransactionId}", transaction.TransactionId);
                        }
                    }

                    var transactionList = completedTransactions.ToList();
                    if (transactionList.Any())
                    {
                        _logger.LogDebug("Processed {Count} completed payments", transactionList.Count);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in payment processing service");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("Payment Processing Service stopped");
        }
    }
}