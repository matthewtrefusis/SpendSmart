namespace SpendSmart.Models
{
    public class BudgetViewModel
    {
        public DateTime Month { get; set; }
        public decimal ActualExpenses { get; set; }
        public decimal? OverallLimit { get; set; }
        public List<CategoryBudgetRowViewModel> Categories { get; set; } = new();
    }

    public class CategoryBudgetRowViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal ActualExpenses { get; set; }
        public decimal? Limit { get; set; }
    }
}
