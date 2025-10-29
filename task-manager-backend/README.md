# Task Management API

A full-featured RESTful API built with .NET 9.0 for managing projects and tasks. Includes JWT authentication, Entity Framework Core, and comprehensive CRUD operations.

## Features

- **JWT Authentication** - Secure token-based authentication
- **User Management** - Registration, login, and profile management
- **Project Management** - Create and manage multiple projects
- **Task Management** - Full CRUD operations for tasks with status tracking
- **Entity Framework Core** - SQL Server database with migrations
- **Swagger UI** - Interactive API documentation
- **Error Handling** - Global exception handling middleware
- **Data Validation** - Request validation with data annotations

## Tech Stack

- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9.0** - ORM for database operations
- **SQLite** - Lightweight embedded database (no SQL Server required!)
- **JWT Bearer Authentication** - Token-based security
- **Swagger/OpenAPI** - API documentation
- **BCrypt.Net** - Password hashing

## Project Structure

```
TaskManagementAPI/
├── Controllers/          # API endpoints
│   ├── AuthController.cs
│   ├── ProjectsController.cs
│   └── TasksController.cs
├── Services/            # Business logic layer
│   ├── AuthService.cs
│   ├── ProjectService.cs
│   └── TaskService.cs
├── Models/              # Entity models
│   ├── User.cs
│   ├── Project.cs
│   └── TaskItem.cs
├── DTOs/                # Data transfer objects
│   ├── AuthDTOs.cs
│   ├── ProjectDTOs.cs
│   ├── TaskItemDTOs.cs
│   └── UserDto.cs
├── Data/                # Database context
│   └── ApplicationDbContext.cs
├── Helpers/             # Utility classes
│   └── JwtHelper.cs
├── Middleware/          # Custom middleware
│   └── ErrorHandlingMiddleware.cs
└── Program.cs           # Application configuration
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- That's it! SQLite is embedded, no database installation needed
- Optional: Visual Studio 2022, VS Code, or Rider

### Installation

1. **Clone or navigate to the project directory**
   ```bash
   cd integrant-backend-demo
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```
   This creates a `TaskManagement.db` file automatically!

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access Swagger UI**
   
   Open your browser and navigate to the URL shown in the terminal (usually `http://localhost:5199`)

## API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and get JWT token | No |
| GET | `/api/auth/me` | Get current user info | Yes |

### Projects

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/projects` | Get all user projects | Yes |
| GET | `/api/projects/{id}` | Get project details | Yes |
| POST | `/api/projects` | Create new project | Yes |
| PUT | `/api/projects/{id}` | Update project | Yes |
| DELETE | `/api/projects/{id}` | Delete project | Yes |

### Tasks

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/projects/{projectId}/tasks` | Get all tasks | Yes |
| GET | `/api/projects/{projectId}/tasks/{id}` | Get task details | Yes |
| POST | `/api/projects/{projectId}/tasks` | Create new task | Yes |
| PUT | `/api/projects/{projectId}/tasks/{id}` | Update task | Yes |
| DELETE | `/api/projects/{projectId}/tasks/{id}` | Delete task | Yes |

## Usage Examples

### 1. Register a new user

```bash
POST /api/auth/register
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "SecurePass123",
  "firstName": "John",
  "lastName": "Doe"
}
```

### 2. Login

```bash
POST /api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "SecurePass123"
}
```

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "email": "john@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

### 3. Create a project (requires authentication)

```bash
POST /api/projects
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "name": "Website Redesign",
  "description": "Complete redesign of company website"
}
```

### 4. Create a task

```bash
POST /api/projects/1/tasks
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "title": "Design homepage mockup",
  "description": "Create initial design concepts",
  "priority": 2,
  "dueDate": "2025-11-15T00:00:00Z"
}
```

### 5. Update task status

```bash
PUT /api/projects/1/tasks/1
Authorization: Bearer {your-jwt-token}
Content-Type: application/json

{
  "status": 1,
  "priority": 3
}
```

## Task Status Enum

- `0` - Todo
- `1` - InProgress
- `2` - InReview
- `3` - Done

## Task Priority Enum

- `0` - Low
- `1` - Medium
- `2` - High
- `3` - Critical

## Database Schema

### Users
- Id (PK)
- Email (Unique)
- PasswordHash
- FirstName
- LastName
- CreatedAt
- UpdatedAt

### Projects
- Id (PK)
- Name
- Description
- OwnerId (FK → Users)
- CreatedAt
- UpdatedAt

### Tasks
- Id (PK)
- Title
- Description
- Status (Enum)
- Priority (Enum)
- DueDate
- ProjectId (FK → Projects)
- AssignedToUserId (FK → Users, nullable)
- CreatedAt
- UpdatedAt

## Configuration

### JWT Settings

Located in `appsettings.json`:

```json
"Jwt": {
  "Key": "YourSecretKeyHere",
  "Issuer": "TaskManagementAPI",
  "Audience": "TaskManagementAPIUsers"
}
```

**Important:** Change the JWT secret key in production!

## Development

### Running Migrations

Create a new migration:
```bash
dotnet ef migrations add MigrationName
```

Apply migrations:
```bash
dotnet ef database update
```

Rollback migration:
```bash
dotnet ef database update PreviousMigrationName
```

### Building for Production

```bash
dotnet publish -c Release -o ./publish
```

## Security Features

- Password hashing with BCrypt
- JWT token-based authentication
- Token expiration (7 days default)
- Authorization middleware
- CORS configuration
- Input validation
- SQL injection protection via EF Core

## Error Handling

The API uses global error handling middleware that returns consistent error responses:

```json
{
  "error": "Error description",
  "message": "Detailed message"
}
```

## Testing with Swagger

1. Start the application
2. Navigate to the Swagger UI (root URL)
3. Use the `/api/auth/register` or `/api/auth/login` endpoint
4. Copy the JWT token from the response
5. Click the "Authorize" button at the top
6. Enter: `Bearer {your-token}`
7. Now you can test all authenticated endpoints

## Future Enhancements

- Task comments and attachments
- Project sharing and collaboration
- Real-time notifications with SignalR
- Email notifications
- Task filtering and search
- Activity logs and audit trail
- Unit and integration tests
- Docker containerization

## License

MIT License - feel free to use this project for learning and demonstration purposes.

## Author

Created as a backend learning demonstration project.

