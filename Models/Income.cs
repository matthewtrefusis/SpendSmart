using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class Income
    {
        public int Id { get; set; }
        public decimal Value { get; set; }

        [Required]
        public string? Description { get; set; }

    }
}
