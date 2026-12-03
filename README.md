# Lab 7 — ASP.NET Core Razor Pages CRUD (`Books Management System`)

Implemented per the Lab 7 tutorials (`https://youtu.be/QzvYAsYW8NQ` and `https://youtu.be/U8MzmoG9y0w`).

## Features
- ASP.NET Core 8 Razor Pages (`Books_Management_System`)
- Direct ADO.NET CRUD using `Microsoft.Data.SqlClient`
- Pages: `/Books/Index`, `/Books/Create`, `/Books/Edit/{id}`, `/Books/Delete/{id}`
- Parameterized SQL queries with `DBNull.Value` null-handling and `404 NotFound()` guards

## Database Setup
Run `setup_db.sql` against `(LocalDB)\MSSQLLocalDB` to create `BMS_Db1` and `dbo.books`.

## Running
```powershell
dotnet restore
dotnet run
```
