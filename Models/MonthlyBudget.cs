using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class MonthlyBudget
    {
        public int Id { get; set; }

        public int Year { get; set; }
        public int Month { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [Range(typeof(decimal), "0.01", "999999999.99")]
        public decimal Limit { get; set; }
    }
}
