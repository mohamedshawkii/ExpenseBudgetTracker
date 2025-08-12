using ExpenseBudgetTracker.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpenseBudgetTracker.Models.Identity
{
    public class ApplicationUser : IdentityUser
    {
        [JsonIgnore]
        public string Password { get; set; } = string.Empty;
        
        [JsonIgnore]
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
