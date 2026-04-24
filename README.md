# TicketAPI (Ticket / Issue Management System)

Beginner-friendly, industry-structured ASP.NET Core Web API for managing Tickets and their Comments.

## Tech stack

- ASP.NET Core Web API (controller-based)
- Entity Framework Core + SQLite
- Swagger (OpenAPI) UI

## Features

- Create a ticket
- Get all tickets
- Get ticket by id
- Update ticket status (Open / InProgress / Closed)
- Delete a ticket
- Add comment to a ticket
- Get comments for a ticket

## Prerequisites

- .NET SDK (this project targets `net10.0`)

## Project structure

```
TicketAPI/
  Controllers/
    TicketsController.cs
  Data/
    AppDbContext.cs
    AppDbContextFactory.cs
  Migrations/
    * (EF Core migrations)
  Models/
    Ticket.cs
    Comment.cs
    TicketStatus.cs
    TicketPriority.cs
    CreateTicketRequest.cs
    UpdateTicketStatusRequest.cs
    AddCommentRequest.cs
  Repositories/
    ITicketRepository.cs
    TicketRepository.cs
    ICommentRepository.cs
    CommentRepository.cs
  Services/
    ITicketService.cs
    TicketService.cs
    ICommentService.cs
    CommentService.cs
  Program.cs
  appsettings.json
  tickets.db (created after first run / migration)
```

## How it works (request flow)

1. `Controllers/TicketsController.cs` receives HTTP requests and returns HTTP responses.
2. Controller calls `Services/*` for business logic.
3. Services call `Repositories/*` for database operations.
4. Repositories use EF Core via `Data/AppDbContext.cs` to read/write SQLite (`tickets.db`).

## Configuration

- SQLite connection string is in `appsettings.json`:
  - `ConnectionStrings:DefaultConnection = Data Source=tickets.db`
- `Program.cs` also runs `dbContext.Database.Migrate()` on startup to ensure the DB schema exists.

## Install packages

If you cloned/copied the repo and packages aren’t restored yet:

```bash
dotnet restore
```

## EF Core migrations (create/update DB)

This repo uses a *local tool* for EF Core (`dotnet-tools.json`), so run EF like this:

Create a new migration:

```bash
dotnet tool run dotnet-ef migrations add <MigrationName>
```

Update the database:

```bash
dotnet tool run dotnet-ef database update
```

## Run the API

```bash
dotnet run
```

Swagger UI:

- `http://localhost:5199/swagger`
- If you run the HTTPS profile: `https://localhost:7135/swagger`

Stop the API:

- Press `Ctrl + C` in the terminal running it

## API endpoints

Base route: `/api/tickets`

### Create Ticket

`POST /api/tickets`

```json
{
  "title": "Login bug",
  "description": "Users cannot login",
  "priority": "High"
}
```

### Get All Tickets

`GET /api/tickets`

### Get Ticket By Id

`GET /api/tickets/{id}`

### Update Ticket Status

`PUT /api/tickets/{id}/status`

```json
{
  "status": "InProgress"
}
```

Valid statuses: `Open`, `InProgress`, `Closed`

### Delete Ticket

`DELETE /api/tickets/{id}`

### Add Comment to Ticket

`POST /api/tickets/{id}/comments`

```json
{
  "message": "I’m looking into this."
}
```

### Get Comments for a Ticket

`GET /api/tickets/{id}/comments`

## Notes

- `CreatedAt` timestamps are stored as UTC (`DateTime.UtcNow`).
- Enums are serialized as strings in JSON (so you can send `"High"` instead of `2`).

## Common troubleshooting

- Port already in use: stop the running `dotnet`/`TicketAPI` process, then run again.
- Database changes not showing: run `dotnet tool run dotnet-ef database update` (or delete `tickets.db` only if you don’t need the data).

