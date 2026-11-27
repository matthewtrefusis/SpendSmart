namespace SpendSmart.Models
{
    public class DashboardViewModel
    {
        public DateTime Month { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal MonthlyExpenses { get; set; }
        public decimal NetCashFlow => MonthlyIncome - MonthlyExpenses;
        public decimal? OverallBudgetLimit { get; set; }
        public decimal OverallBudgetUsed { get; set; }
        public List<DashboardTransactionViewModel> RecentTransactions { get; set; } = new();
        public List<MonthlyTrendViewModel> Trends { get; set; } = new();
    }

    public class DashboardTransactionViewModel
    {
        public DateTime Date { get; set; }
        public decimal Value { get; set; }
        public string? Description { get; set; }
        public bool IsIncome { get; set; }
        public string? CategoryName { get; set; }
    }

    public class MonthlyTrendViewModel
    {
        public DateTime Month { get; set; }
        public decimal Income { get; set; }
        public decimal Expenses { get; set; }
        public double IncomeHeight { get; set; }
        public double ExpenseHeight { get; set; }
    }
}
