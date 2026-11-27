using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace SpendSmart.Services
{
    public class RecurringTransactionService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RecurringTransactionService> _logger;

        public RecurringTransactionService(
            IServiceScopeFactory scopeFactory,
            ILogger<RecurringTransactionService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

                try
                {
                    await CreateDueTransactions(stoppingToken);
                }
                catch (Exception exception) when (exception is DbUpdateException or SqliteException)
                {
                    _logger.LogError(exception, "Failed to process recurring transactions.");
                }
            }
        }

        private async Task CreateDueTransactions(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<RecurringTransactionProcessor>();
            await processor.CreateDueTransactionsAsync(cancellationToken);
        }
    }
}
