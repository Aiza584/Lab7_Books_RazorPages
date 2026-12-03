using Books_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Books_Management_System.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public EditModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            string? connStr = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connStr))
            {
                throw new InvalidOperationException("DefaultConnection is missing.");
            }

            using var con = new SqlConnection(connStr);
            using var cmd = new SqlCommand(
                "SELECT Id, title, author, description, publisher, status, category FROM dbo.books WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return NotFound();
            }

            Book = new Book
            {
                Id = reader.GetInt32(0),
                title = reader.IsDBNull(1) ? null : reader.GetString(1),
                author = reader.IsDBNull(2) ? null : reader.GetString(2),
                description = reader.IsDBNull(3) ? null : reader.GetString(3),
                publisher = reader.IsDBNull(4) ? null : reader.GetString(4),
                status = reader.IsDBNull(5) ? null : reader.GetString(5),
                category = reader.IsDBNull(6) ? null : reader.GetString(6)
            };

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string? connStr = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connStr))
            {
                throw new InvalidOperationException("DefaultConnection is missing.");
            }

            using var con = new SqlConnection(connStr);
            using var cmd = new SqlCommand(
                @"UPDATE dbo.books
                  SET title = @title,
                      author = @author,
                      description = @description,
                      publisher = @publisher,
                      status = @status,
                      category = @category
                  WHERE Id = @Id", con);

            cmd.Parameters.AddWithValue("@Id", Book.Id);
            cmd.Parameters.AddWithValue("@title", (object?)Book.title ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@author", (object?)Book.author ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@description", (object?)Book.description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@publisher", (object?)Book.publisher ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", (object?)Book.status ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@category", (object?)Book.category ?? DBNull.Value);

            con.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
            {
                return NotFound();
            }

            return RedirectToPage("Index");
        }
    }
}
