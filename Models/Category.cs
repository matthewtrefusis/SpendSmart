using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public TransactionType Type { get; set; }
    }
}
