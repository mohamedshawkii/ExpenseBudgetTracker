# Expense Budget Tracker API

A secure ASP.NET Core Web API for tracking personal expenses and budgets with JWT authentication and role-based authorization.

## Features

- 🔐 **JWT Authentication** with refresh tokens
- 👥 **Role-based Authorization** (Admin/User)
- 💰 **Expense Management** with categories
- 📊 **Budget Tracking** by month
- 🛡️ **Security Features** (Input validation, CORS)
- 📝 **Comprehensive Logging**
- 🏥 **Health Checks**

## Technology Stack

- **.NET 9.0** - Latest .NET framework
- **Entity Framework Core** - ORM for database operations
- **SQL Server** - Database
- **ASP.NET Core Identity** - Authentication and authorization
- **JWT Bearer Tokens** - Stateless authentication
- **FluentValidation** - Input validation

## Prerequisites

- .NET 9.0 SDK
- SQL Server (or SQL Server Express)

## Quick Start

### Local Development

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd ExpenseBudgetTracker
   ```

2. **Update configuration**
   - Update `appsettings.Development.json` with your database connection string
   - Set a secure JWT key for development

3. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the API**
   - API: https://localhost:7109
   - Health Check: https://localhost:7109/health
   - OpenAPI Documentation: https://localhost:7109/openapi

## API Endpoints

### Authentication
- `POST /api/authentication/register` - Register new user
- `POST /api/authentication/login` - Login user
- `POST /api/authentication/logout` - Logout user
- `POST /api/authentication/refresh-token` - Refresh access token
- `GET /api/authentication/me` - Get current user info

### Expenses (Requires Authentication)
- `GET /api/expense/all` - Get all user expenses
- `GET /api/expense/{id}` - Get expense by ID
- `POST /api/expense/add` - Add new expense
- `PUT /api/expense/update` - Update expense
- `DELETE /api/expense/delete/{id}` - Delete expense
- `GET /api/expense/by-date-range` - Get expenses by date range

### Categories (Admin only for modifications)
- `GET /api/category/all` - Get all categories
- `GET /api/category/{id}` - Get category by ID
- `POST /api/category/add` - Add new category (Admin)
- `PUT /api/category/update` - Update category (Admin)
- `DELETE /api/category/delete/{id}` - Delete category (Admin)
- `GET /api/category/with-expense-count` - Get categories with expense counts

### Budgets (Requires Authentication)
- `GET /api/budget/all` - Get all user budgets
- `GET /api/budget/{id}` - Get budget by ID
- `GET /api/budget/by-month/{month}` - Get budget by month
- `POST /api/budget/add` - Add new budget
- `PUT /api/budget/update` - Update budget
- `DELETE /api/budget/delete/{id}` - Delete budget

## Configuration

### Development Settings

Update `appsettings.Development.json` with your local settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(local); Database=ExpenseBudgetTrackerDB; Trusted_Connection=true; TrustServerCertificate=true"
  },
  "JWT": {
    "Key": "Your-Development-Secret-Key-Change-In-Production",
    "Issuer": "https://localhost:7109",
    "Audience": "https://localhost:7109",
    "ExpiryInMinutes": 60
  },
  "AllowedOrigins": "http://localhost:4200,http://localhost:3000"
}
```

## Security Features

- **JWT Authentication** with secure token validation
- **Role-based Authorization** for different user types
- **CORS Configuration** for cross-origin requests
- **Input Validation** using FluentValidation
- **SQL Injection Protection** through Entity Framework
- **XSS Protection** through proper content types

## Database Schema

### Users
- `ApplicationUser` - Extended Identity user with expense relationship

### Expenses
- `Expense` - User expenses with category and amount tracking

### Categories
- `Category` - Expense categories managed by admins

### Budgets
- `Budget` - Monthly budget tracking per user

## Development

### Project Structure
```
ExpenseBudgetTracker/
├── Auth/                    # Authentication and authorization
│   ├── Implementation/      # Service implementations
│   ├── Interface/          # Service interfaces
│   └── Validations/        # Input validation
├── Controllers/            # API controllers
├── Data/                   # Database context
├── DependencyInjection/    # Service registration
├── Models/                 # Entity models
│   ├── Identity/          # User-related models
│   ├── Implementation/    # Repository implementation
│   └── Interfaces/        # Repository interfaces
└── Migrations/            # Database migrations
```

### Adding New Features

1. **Create Entity Model** in `Models/` directory
2. **Add DbSet** to `ApplicationDbContext`
3. **Create Migration** using `dotnet ef migrations add`
4. **Create Repository** implementing `IGeneric<T>`
5. **Create Controller** with proper authorization
6. **Add Validation** using FluentValidation
7. **Update Service Container** for dependency injection

## Monitoring and Health Checks

The application includes built-in health checks at `/health` endpoint that monitor:
- Database connectivity
- Application status

## Logging

The application uses structured logging with different levels:
- **Information** - General application events
- **Warning** - Potential issues
- **Error** - Exceptions and errors

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For support and questions, please open an issue in the repository.
