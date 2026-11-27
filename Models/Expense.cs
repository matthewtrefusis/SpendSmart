using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Range(typeof(decimal), "0.01", "999999999.99")]
        public decimal Value { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        [StringLength(100)]
        public string Description { get; set; } = string.Empty;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
