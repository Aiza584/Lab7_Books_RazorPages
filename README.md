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

## Repository
https://github.com/Aiza584/Lab7_Books_RazorPages

## Lab Manual
The full lab manual for Labs 6–10, with the code walkthrough, screenshots and UML diagrams, is in [docs/Labs_6_to_10_Lab_Manual.docx](docs/Labs_6_to_10_Lab_Manual.docx).

| Lab | Repository |
|---|---|
| Lab 6 | https://github.com/Aiza584/Lab6_GridView_WebForms |
| Lab 7 | https://github.com/Aiza584/Lab7_Books_RazorPages |
| Lab 8 | https://github.com/Aiza584/Lab8_Products_Razor_Repository |
| Lab 9 | https://github.com/Aiza584/Lab9_Products_MVC |
| Lab 10 | https://github.com/Aiza584/Lab10_Products_REST_API |

## UML Diagrams

### Use Case Diagram
![Use Case Diagram](docs/diagrams/lab7_usecase.png)

### Class Diagram
![Class Diagram](docs/diagrams/lab7_class.png)

### Sequence Diagram
![Sequence Diagram](docs/diagrams/lab7_sequence.png)
