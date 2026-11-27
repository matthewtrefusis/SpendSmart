namespace SpendSmart.Models
{
    public class TransactionsViewModel
    {
        public string? Search { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? CategoryId { get; set; }
        public TransactionType? Type { get; set; }
        public List<Category> Categories { get; set; } = new();
        public List<TransactionRowViewModel> Transactions { get; set; } = new();
    }

    public class TransactionRowViewModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Value { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public TransactionType Type { get; set; }
    }
}
