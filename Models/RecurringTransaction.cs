using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public enum RecurrenceFrequency
    {
        Weekly,
        Monthly
    }

    public class RecurringTransaction
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999.99")]
        public decimal Value { get; set; }

        public TransactionType Type { get; set; }
        public RecurrenceFrequency Frequency { get; set; }
        public DateTime NextDueDate { get; set; } = DateTime.Today;
        public int DayOfMonth { get; set; } = DateTime.Today.Day;
        public bool IsActive { get; set; } = true;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
