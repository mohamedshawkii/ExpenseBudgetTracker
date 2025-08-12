using System.ComponentModel.DataAnnotations;

namespace ExpenseBudgetTracker.Models
{
    public class Budget
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        public DateOnly Month { get; set; }
        
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Budget amount must be greater than 0")]
        public decimal BudgetAmount { get; set; }
    }
}
