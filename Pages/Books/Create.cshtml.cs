using Books_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Books_Management_System.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CreateModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        public void OnGet()
        {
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
                @"INSERT INTO dbo.books (title, author, description, publisher, status, category)
                  VALUES (@title, @author, @description, @publisher, @status, @category)", con);

            cmd.Parameters.AddWithValue("@title", (object?)Book.title ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@author", (object?)Book.author ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@description", (object?)Book.description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@publisher", (object?)Book.publisher ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", (object?)Book.status ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@category", (object?)Book.category ?? DBNull.Value);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
