using ExpenseBudgetTracker.Server.Data;
using ExpenseBudgetTracker.Server.Models;
using ExpenseBudgetTracker.Server.Models.Implementation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ExpenseBudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly Repository<Expense> _expenseService;
        private readonly ILogger<ExpenseController> _logger;

        public ExpenseController(ApplicationDbContext context, ILogger<ExpenseController> logger)
        {
            _expenseService = new Repository<Expense>(context);
            _logger = logger;
        }

        /// <summary>
        /// Add a new expense for the current user
        /// </summary>
        /// <param name="expense">Expense data</param>
        /// <returns>Created expense</returns>
        [HttpPost("add")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Add(Expense expense)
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

                expense.UserId = userId;
                expense.Date = DateTime.UtcNow;

                await _expenseService.AddAsync(expense);
                
                _logger.LogInformation("Expense added successfully by user {UserId}", userId);
                return CreatedAtAction(nameof(GetById), new { id = expense.Id }, expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding expense");
                return StatusCode(500, new { Message = "An error occurred while adding the expense" });
            }
        }

        /// <summary>
        /// Update an existing expense
        /// </summary>
        /// <param name="expense">Updated expense data</param>
        /// <returns>Update result</returns>
        [HttpPut("update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Expense expense)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                // Verify the expense belongs to the current user
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                var existingExpense = await _expenseService.GetByIdAsync(expense.Id);
                if (existingExpense == null)
                {
                    return NotFound(new { Message = "Expense not found" });
                }

                if (existingExpense.UserId != userId)
                {
                    return Forbid();
                }

                expense.UserId = userId; // Ensure the user ID cannot be changed
                var result = await _expenseService.UpdateAsync(expense);
                
                _logger.LogInformation("Expense updated successfully by user {UserId}", userId);
                return Ok(new { Message = "Expense updated successfully", RowsAffected = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating expense");
                return StatusCode(500, new { Message = "An error occurred while updating the expense" });
            }
        }

        /// <summary>
        /// Delete an expense
        /// </summary>
        /// <param name="id">Expense ID</param>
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

                // Verify the expense belongs to the current user
                var existingExpense = await _expenseService.GetByIdAsync(id);
                if (existingExpense == null)
                {
                    return NotFound(new { Message = "Expense not found" });
                }

                if (existingExpense.UserId != userId)
                {
                    return Forbid();
                }

                var result = await _expenseService.DeleteAsync(id);
                
                _logger.LogInformation("Expense deleted successfully by user {UserId}", userId);
                return Ok(new { Message = "Expense deleted successfully", RowsAffected = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting expense");
                return StatusCode(500, new { Message = "An error occurred while deleting the expense" });
            }
        }

        /// <summary>
        /// Get all expenses for the current user
        /// </summary>
        /// <returns>List of user's expenses</returns>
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

                // Get all expenses for the current user with category information
                var expenses = await _expenseService.GetAllAsync(e => e.Category!);
                var userExpenses = expenses.Where(e => e.UserId == userId).ToList();
                
                return Ok(userExpenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting expenses");
                return StatusCode(500, new { Message = "An error occurred while retrieving expenses" });
            }
        }

        /// <summary>
        /// Get a specific expense by ID
        /// </summary>
        /// <param name="id">Expense ID</param>
        /// <returns>Expense details</returns>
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

                var expense = await _expenseService.GetByIdAsync(id, e => e.Category!, e => e.ApplicationUser!);
                if (expense == null)
                {
                    return NotFound(new { Message = "Expense not found" });
                }

                // Verify the expense belongs to the current user
                if (expense.UserId != userId)
                {
                    return Forbid();
                }

                return Ok(expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting expense by ID");
                return StatusCode(500, new { Message = "An error occurred while retrieving the expense" });
            }
        }

        /// <summary>
        /// Get expenses by date range for the current user
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        /// <returns>Filtered expenses</returns>
        [HttpGet("by-date-range")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                if (startDate > endDate)
                {
                    return BadRequest(new { Message = "Start date cannot be after end date" });
                }

                var expenses = await _expenseService.GetAllAsync(e => e.Category!);
                var filteredExpenses = expenses
                    .Where(e => e.UserId == userId && e.Date >= startDate && e.Date <= endDate)
                    .OrderByDescending(e => e.Date)
                    .ToList();

                return Ok(filteredExpenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting expenses by date range");
                return StatusCode(500, new { Message = "An error occurred while retrieving expenses" });
            }
        }
    }
}
