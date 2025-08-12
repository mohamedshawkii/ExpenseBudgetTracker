using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using ExpenseBudgetTracker.Server.Data;
using ExpenseBudgetTracker.Server.Models.Implementation;
using ExpenseBudgetTracker.Server.Models.Interfaces;
using ExpenseBudgetTracker.Server.Models;
using FluentValidation.AspNetCore;
using FluentValidation;
using ExpenseBudgetTracker.Models.Identity;
using ExpenseBudgetTracker.Auth.Validations.Authentication;
using ExpenseBudgetTracker.Auth.Implementation;
using ExpenseBudgetTracker.Auth.Interface.Validations;
using ExpenseBudgetTracker.Auth.Interface.Authentication;
using ExpenseBudgetTracker.Auth.Interface;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ExpenseBudgetTracker.Models;

namespace ExpenseBudgetTracker.Server.DependencyInjection;
public static class ServiceContainer
{
    public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration config)
    {
        string connectionString = "DefaultConnection";
        services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(config.GetConnectionString(connectionString),
            sqlOptions => 
            {
                sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: config.GetValue<int>("Database:MaxRetryCount", 3),
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(config.GetValue<int>("Database:CommandTimeout", 30));
            }).ConfigureWarnings(warnings => warnings.Log(RelationalEventId.PendingModelChangesWarning)),
        ServiceLifetime.Scoped);

        var allowedOrigins = config.GetValue<string>("AllowedOrigins")?.Split(",") ?? new string[] { "http://localhost:4200" };

        services.AddCors(option => {
            option.AddDefaultPolicy(policy => {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        services.AddAuthentication(
            options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }
        ).AddJwtBearer(options => {
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = config["JWT:Issuer"],
                ValidAudience = config["JWT:Audience"],
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Key"] ?? throw new InvalidOperationException("JWT Key is not configured")))
            };
        });

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredUniqueChars = 1;
            
            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;
            
            // User settings
            options.User.RequireUniqueEmail = true;
        }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

        services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = 
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

            options.JsonSerializerOptions.DefaultIgnoreCondition = 
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

        services.AddControllersWithViews();
        services.AddRazorPages();
        services.AddMvc(action => action.EnableEndpointRouting = false);

        // Repository services
        services.AddScoped<IGeneric<Expense>, Repository<Expense>>();
        services.AddScoped<IGeneric<Category>, Repository<Category>>();
        services.AddScoped<IGeneric<Budget>, Repository<Budget>>();
      
        // Validation and Authentication services
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
        services.AddScoped<IValidationService, ValidationService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        services.AddScoped<IUserManagement, UserManagment>();
        services.AddScoped<IRoleManagement, RoleManagement>();
        services.AddScoped<ITokenManagement, TokenManagement>();

        return services;
    }
}
