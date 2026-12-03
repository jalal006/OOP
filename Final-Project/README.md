# Equipment Maintenance Log

A C# console app for recording equipment faults and tracking their status. The app uses an ASP.NET Core Web API and SQL Server.

## Run on Windows

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [SQL Server Express LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb).

In `Final-Project`, start the API:

```powershell
dotnet run --project MaintenanceLog.Api
```

The API listens on `http://localhost:5086` and creates the local database with three sample records on first run.

For a configured SQL Server connection, run `database/02-create-maintenance-records.sql` in the assigned database. Run it again when upgrading from the old deleted flag. It converts flagged reports to the Deleted status and keeps their original IDs. LocalDB runs this script at startup.

In a second terminal in `Final-Project`, start the console app:

```powershell
dotnet run --project MaintenanceLog.Console
```

## Controls

- **Home** — Enter a record ID to open Details. Press **E** and enter an ID to edit, or press **D** and enter an ID to set its status to Deleted. Press **S** to search, **A** to show the full Home list, **N** to add a record, or **Q** to quit.
- **Details** — Press **E** to edit an existing record or **B** to go back. In empty Details, press **N** to enter a new record. Home refreshes after a change.
- **Deleted status** — When editing, choose **4** to set the status to Deleted. This keeps the report and its ID in the database and hides it from Home and search. New reports start as Open, In Progress, or Resolved.

## Project structure

- `MaintenanceLog.Console` — Home and Details menus and HTTP client
- `MaintenanceLog.Api` — API controller, repository interface, and SQL Server implementation
- `MaintenanceLog.Contracts` — Shared record and request types
- `database` — SQL Server scripts
