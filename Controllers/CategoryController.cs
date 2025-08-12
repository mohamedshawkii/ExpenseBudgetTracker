using ExpenseBudgetTracker.Server.Data;
using ExpenseBudgetTracker.Server.Models.Implementation;
using ExpenseBudgetTracker.Server.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseBudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly Repository<Category> _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ApplicationDbContext context, ILogger<CategoryController> logger)
        {
            _categoryService = new Repository<Category>(context);
            _logger = logger;
        }

        /// <summary>
        /// Add a new category (Admin only)
        /// </summary>
        /// <param name="category">Category data</param>
        /// <returns>Created category</returns>
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add(Category category)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                await _categoryService.AddAsync(category);
                
                _logger.LogInformation("Category added successfully by admin");
                return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding category");
                return StatusCode(500, new { Message = "An error occurred while adding the category" });
            }
        }

        /// <summary>
        /// Update an existing category (Admin only)
        /// </summary>
        /// <param name="category">Updated category data</param>
        /// <returns>Update result</returns>
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Category category)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                var existingCategory = await _categoryService.GetByIdAsync(category.CategoryId);
                if (existingCategory == null)
                {
                    return NotFound(new { Message = "Category not found" });
                }

                var result = await _categoryService.UpdateAsync(category);
                
                _logger.LogInformation("Category updated successfully by admin");
                return Ok(new { Message = "Category updated successfully", RowsAffected = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating category");
                return StatusCode(500, new { Message = "An error occurred while updating the category" });
            }
        }

        /// <summary>
        /// Delete a category (Admin only)
        /// </summary>
        /// <param name="id">Category ID</param>
        /// <returns>Delete result</returns>
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingCategory = await _categoryService.GetByIdAsync(id);
                if (existingCategory == null)
                {
                    return NotFound(new { Message = "Category not found" });
                }

                // Check if category has associated expenses
                var categoryWithExpenses = await _categoryService.GetByIdAsync(id, c => c.Expenses);
                if (categoryWithExpenses?.Expenses?.Any() == true)
                {
                    return BadRequest(new { Message = "Cannot delete category with associated expenses" });
                }

                var result = await _categoryService.DeleteAsync(id);
                
                _logger.LogInformation("Category deleted successfully by admin");
                return Ok(new { Message = "Category deleted successfully", RowsAffected = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting category");
                return StatusCode(500, new { Message = "An error occurred while deleting the category" });
            }
        }

        /// <summary>
        /// Get all categories (Available to all authenticated users)
        /// </summary>
        /// <returns>List of all categories</returns>
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var categories = await _categoryService.GetAllAsync(c => c.Expenses);
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting categories");
                return StatusCode(500, new { Message = "An error occurred while retrieving categories" });
            }
        }

        /// <summary>
        /// Get a specific category by ID (Available to all authenticated users)
        /// </summary>
        /// <param name="id">Category ID</param>
        /// <returns>Category details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var category = await _categoryService.GetByIdAsync(id, c => c.Expenses);
                if (category == null)
                {
                    return NotFound(new { Message = "Category not found" });
                }

                return Ok(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting category by ID");
                return StatusCode(500, new { Message = "An error occurred while retrieving the category" });
            }
        }

        /// <summary>
        /// Get categories with expense count (Available to all authenticated users)
        /// </summary>
        /// <returns>List of categories with expense counts</returns>
        [HttpGet("with-expense-count")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetWithExpenseCount()
        {
            try
            {
                var categories = await _categoryService.GetAllAsync(c => c.Expenses);
                var categoriesWithCount = categories.Select(c => new
                {
                    c.CategoryId,
                    c.Name,
                    ExpenseCount = c.Expenses?.Count ?? 0
                }).ToList();

                return Ok(categoriesWithCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting categories with expense count");
                return StatusCode(500, new { Message = "An error occurred while retrieving categories" });
            }
        }
    }
}
