using ExpenseBudgetTracker.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpenseBudgetTracker.Server.Models
{
    public class Expense
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Expense amount must be greater than 0")]
        public decimal ExpenseAmount { get; set; }
        
        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [JsonIgnore]
        public ApplicationUser? ApplicationUser { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        [JsonIgnore]
        public Category? Category { get; set; }
    }
}
