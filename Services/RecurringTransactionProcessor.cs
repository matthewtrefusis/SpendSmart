using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;

namespace SpendSmart.Services
{
    public class RecurringTransactionProcessor
    {
        private readonly SpendSmartDbContext _dbContext;

        public RecurringTransactionProcessor(SpendSmartDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateDueTransactionsAsync(CancellationToken cancellationToken = default)
        {
            var dueTransactions = await _dbContext.RecurringTransactions
                .Where(transaction => transaction.IsActive && transaction.NextDueDate.Date <= DateTime.Today)
                .ToListAsync(cancellationToken);

            foreach (var recurring in dueTransactions)
            {
                while (recurring.NextDueDate.Date <= DateTime.Today)
                {
                    if (recurring.Type == TransactionType.Income)
                    {
                        _dbContext.Income.Add(new Income
                        {
                            Date = recurring.NextDueDate.Date,
                            Value = recurring.Value,
                            Description = recurring.Description,
                            CategoryId = recurring.CategoryId
                        });
                    }
                    else
                    {
                        _dbContext.Expenses.Add(new Expense
                        {
                            Date = recurring.NextDueDate.Date,
                            Value = recurring.Value,
                            Description = recurring.Description,
                            CategoryId = recurring.CategoryId
                        });
                    }

                    recurring.NextDueDate = GetNextDueDate(recurring);
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private static DateTime GetNextDueDate(RecurringTransaction recurring)
        {
            if (recurring.Frequency == RecurrenceFrequency.Weekly)
            {
                return recurring.NextDueDate.AddDays(7);
            }

            var nextMonth = recurring.NextDueDate.AddMonths(1);
            var day = Math.Min(recurring.DayOfMonth, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
            return new DateTime(nextMonth.Year, nextMonth.Month, day);
        }
    }
}
