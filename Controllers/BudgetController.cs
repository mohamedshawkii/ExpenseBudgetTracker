using ExpenseBudgetTracker.Server.Data;
using ExpenseBudgetTracker.Server.Models.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ExpenseBudgetTracker.Models;
using System.Security.Claims;

namespace ExpenseBudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BudgetController : ControllerBase
    {
        private readonly Repository<Budget> _budgetService;
        private readonly ILogger<BudgetController> _logger;

        public BudgetController(ApplicationDbContext context, ILogger<BudgetController> logger)
        {
            _budgetService = new Repository<Budget>(context);
            _logger = logger;
        }

        /// <summary>
        /// Add a new budget for the current user
        /// </summary>
        /// <param name="budget">Budget data</param>
        /// <returns>Created budget</returns>
        [HttpPost("add")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Add(Budget budget)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                // Set the current user ID
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                budget.UserId = userId;

                await _budgetService.AddAsync(budget);
                
                _logger.LogInformation("Budget added successfully by user {UserId}", userId);
                return CreatedAtAction(nameof(GetById), new { id = budget.Id }, budget);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding budget");
                return StatusCode(500, new { Message = "An error occurred while adding the budget" });
            }
        }

        /// <summary>
        /// Update an existing budget
        /// </summary>
        /// <param name="budget">Updated budget data</param>
        /// <returns>Update result</returns>
        [HttpPut("update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Budget budget)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                // Verify the budget belongs to the current user
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                var existingBudget = await _budgetService.GetByIdAsync(budget.Id);
                if (existingBudget == null)
                {
                    return NotFound(new { Message = "Budget not found" });
                }

                if (existingBudget.UserId != userId)
                {
                    return Forbid();
                }

                budget.UserId = userId; // Ensure the user ID cannot be changed
                var result = await _budgetService.UpdateAsync(budget);
                
                _logger.LogInformation("Budget updated successfully by user {UserId}", userId);
                return Ok(new { Message = "Budget updated successfully", RowsAffected = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating budget");
                return StatusCode(500, new { Message = "An error occurred while updating the budget" });
            }
        }

        /// <summary>
        /// Delete a budget
        /// </summary>
        /// <param name="id">Budget ID</param>
        /// <returns>Delete result</returns>
        [HttpDelete("delete/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                // Verify the budget belongs to the current user
                var existingBudget = await _budgetService.GetByIdAsync(id);
                if (existingBudget == null)
                {
                    return NotFound(new { Message = "Budget not found" });
                }

                if (existingBudget.UserId != userId)
                {
                    return Forbid();
                }

                var result = await _budgetService.DeleteAsync(id);
                
                _logger.LogInformation("Budget deleted successfully by user {UserId}", userId);
                return Ok(new { Message = "Budget deleted successfully", RowsAffected = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting budget");
                return StatusCode(500, new { Message = "An error occurred while deleting the budget" });
            }
        }

        /// <summary>
        /// Get all budgets for the current user
        /// </summary>
        /// <returns>List of user's budgets</returns>
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                var budgets = await _budgetService.GetAllAsync();
                var userBudgets = budgets.Where(b => b.UserId == userId).OrderByDescending(b => b.Month).ToList();
                
                return Ok(userBudgets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting budgets");
                return StatusCode(500, new { Message = "An error occurred while retrieving budgets" });
            }
        }

        /// <summary>
        /// Get a specific budget by ID
        /// </summary>
        /// <param name="id">Budget ID</param>
        /// <returns>Budget details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                var budget = await _budgetService.GetByIdAsync(id);
                if (budget == null)
                {
                    return NotFound(new { Message = "Budget not found" });
                }

                // Verify the budget belongs to the current user
                if (budget.UserId != userId)
                {
                    return Forbid();
                }

                return Ok(budget);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting budget by ID");
                return StatusCode(500, new { Message = "An error occurred while retrieving the budget" });
            }
        }

        /// <summary>
        /// Get budget for a specific month
        /// </summary>
        /// <param name="month">Month in YYYY-MM format</param>
        /// <returns>Budget for the specified month</returns>
        [HttpGet("by-month/{month}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByMonth(string month)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                if (!DateOnly.TryParse(month + "-01", out var monthDate))
                {
                    return BadRequest(new { Message = "Invalid month format. Use YYYY-MM format." });
                }

                var budgets = await _budgetService.GetAllAsync();
                var budget = budgets.FirstOrDefault(b => b.UserId == userId && b.Month == monthDate);
                
                if (budget == null)
                {
                    return NotFound(new { Message = "Budget not found for the specified month" });
                }

                return Ok(budget);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting budget by month");
                return StatusCode(500, new { Message = "An error occurred while retrieving the budget" });
            }
        }
    }
}
