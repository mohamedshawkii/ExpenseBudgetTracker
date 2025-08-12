using ExpenseBudgetTracker.Auth.Interface.Authentication;
using ExpenseBudgetTracker.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseBudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationController(
            IAuthenticationService authenticationService,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<AuthenticationController> logger)
        {
            _authenticationService = authenticationService;
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        /// <param name="user">User registration data</param>
        /// <returns>Registration result</returns>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(CreateUser user)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                var result = await _authenticationService.CreateUser(user);
                if (result.Success)
                {
                    _logger.LogInformation("User registered successfully: {Email}", user.Email);
                    return Ok(new { Message = result.Message, Success = true });
                }

                return BadRequest(new { Message = result.Message, Success = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user registration");
                return StatusCode(500, new { Message = "An error occurred during registration" });
            }
        }

        /// <summary>
        /// Login user
        /// </summary>
        /// <param name="loginModel">Login credentials</param>
        /// <returns>Login result with token</returns>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(ApplicationUser loginModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { Message = "Invalid input data", Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
                }

                var result = await _authenticationService.LoginUser(loginModel);
                if (!result.Success)
                {
                    return Unauthorized(new { Message = result.Message, Success = false });
                }

                var user = await _userManager.FindByNameAsync(loginModel.Email!);
                if (user != null)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    
                    // Set secure cookie with token
                    HttpContext.Response.Cookies.Append("AuthToken", result.Token, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTime.UtcNow.AddHours(1)
                    });

                    _logger.LogInformation("User logged in successfully: {Email}", loginModel.Email);
                    return Ok(new { 
                        Message = "Login successful", 
                        Success = true, 
                        Token = result.Token,
                        RefreshToken = result.RefreshToken
                    });
                }

                return Unauthorized(new { Message = "Invalid credentials", Success = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login");
                return StatusCode(500, new { Message = "An error occurred during login" });
            }
        }

        /// <summary>
        /// Logout user
        /// </summary>
        /// <returns>Logout result</returns>
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();
                
                // Remove the auth cookie
                HttpContext.Response.Cookies.Delete("AuthToken");
                
                _logger.LogInformation("User logged out successfully");
                return Ok(new { Message = "User logged out successfully", Success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logout");
                return StatusCode(500, new { Message = "An error occurred during logout" });
            }
        }

        /// <summary>
        /// Refresh access token using refresh token
        /// </summary>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>New access token</returns>
        [HttpPost("refresh-token")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            try
            {
                if (string.IsNullOrEmpty(refreshToken))
                {
                    return BadRequest(new { Message = "Refresh token is required" });
                }

                var result = await _authenticationService.ReviveToken(refreshToken);
                if (result.Success)
                {
                    return Ok(new { 
                        Message = "Token refreshed successfully", 
                        Success = true, 
                        Token = result.Token,
                        RefreshToken = result.RefreshToken
                    });
                }

                return BadRequest(new { Message = result.Message, Success = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during token refresh");
                return StatusCode(500, new { Message = "An error occurred during token refresh" });
            }
        }

        /// <summary>
        /// Get current user information
        /// </summary>
        /// <returns>Current user data</returns>
        [HttpGet("me")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { Message = "User not authenticated" });
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return Unauthorized(new { Message = "User not found" });
                }

                return Ok(new { 
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    EmailConfirmed = user.EmailConfirmed
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting current user");
                return StatusCode(500, new { Message = "An error occurred while getting user information" });
            }
        }
    }
}
