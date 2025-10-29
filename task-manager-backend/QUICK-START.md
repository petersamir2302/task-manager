# Quick Start Guide

## Prerequisites
- .NET 9.0 SDK installed
- That's it! (SQLite is embedded, no database installation needed)

## Setup (5 minutes)

### 1. Restore Dependencies
```bash
dotnet restore
```

### 2. Build the Project
```bash
dotnet build
```

### 3. Apply Database Migrations
```bash
dotnet ef database update
```
This creates `TaskManagement.db` automatically!

### 4. Run the Application
```bash
dotnet run
```

### 5. Open Swagger UI
Navigate to the URL shown in terminal (usually **http://localhost:5199**)

## Testing the API

### Step 1: Register a User
1. In Swagger UI, find `/api/auth/register` endpoint
2. Click "Try it out"
3. Use this example:
```json
{
  "email": "demo@example.com",
  "password": "Demo123!",
  "firstName": "Demo",
  "lastName": "User"
}
```
4. Click "Execute"

### Step 2: Login
1. Find `/api/auth/login` endpoint
2. Use the same credentials:
```json
{
  "email": "demo@example.com",
  "password": "Demo123!"
}
```
3. **Copy the token** from the response

### Step 3: Authorize
1. Click the **"Authorize"** button at the top of Swagger
2. Enter: `Bearer {your-token-here}`
3. Click "Authorize"

### Step 4: Create a Project
1. Find `/api/projects` POST endpoint
2. Try it out:
```json
{
  "name": "My First Project",
  "description": "Testing the API"
}
```

### Step 5: Create a Task
1. Use the project ID from previous response
2. Find `/api/projects/{projectId}/tasks` POST endpoint
3. Try it out:
```json
{
  "title": "My First Task",
  "description": "This is a test task",
  "priority": 1
}
```

### Step 6: Update Task Status
1. Find `/api/projects/{projectId}/tasks/{id}` PUT endpoint
2. Mark it in progress:
```json
{
  "status": 1
}
```

## Alternative: Using HTTP File

If you have VS Code with REST Client extension:

1. Open `API-Examples.http`
2. Update `@token` variable with your token
3. Click "Send Request" on any example

## Troubleshooting

### Database Issues
- Delete `TaskManagement.db` and run migrations again
- Make sure you ran `dotnet ef database update`

### Port Already in Use
- The app will find an available port automatically
- Check terminal output for the actual URL

### Migration Errors
```bash
dotnet ef migrations remove  # Remove last migration
dotnet ef migrations add InitialCreate  # Create new one
dotnet ef database update  # Apply it
```

## Project Structure
```
TaskManagementAPI/
├── Controllers/      → API endpoints
├── Services/         → Business logic
├── Models/           → Database entities
├── DTOs/             → Request/Response models
├── Data/             → Database context
├── Helpers/          → JWT and utilities
└── Middleware/       → Error handling
```

## Key Endpoints Summary

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/auth/register` | POST | Create account |
| `/api/auth/login` | POST | Get JWT token |
| `/api/projects` | GET | List projects |
| `/api/projects` | POST | Create project |
| `/api/projects/{id}` | GET | Get project details |
| `/api/projects/{id}/tasks` | GET | List tasks |
| `/api/projects/{id}/tasks` | POST | Create task |

## Status Codes
- `200` - Success
- `201` - Created
- `204` - Deleted (no content)
- `400` - Bad request (validation error)
- `401` - Unauthorized (need token)
- `404` - Not found
- `500` - Server error

## Next Steps
- Read `README.md` for detailed documentation
- Check `DEMO-NOTES.md` for presentation talking points
- Explore all endpoints in Swagger UI

## Need Help?
- Check console output for errors
- Verify database was created
- Ensure JWT token is properly formatted in Authorization header

