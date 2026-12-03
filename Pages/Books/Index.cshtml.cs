using Books_Management_System.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Books_Management_System.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Book> Books { get; set; } = new();

        public void OnGet()
        {
            string? connStr = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connStr))
            {
                throw new InvalidOperationException("DefaultConnection is missing.");
            }

            using var con = new SqlConnection(connStr);
            using var cmd = new SqlCommand("SELECT Id, title, author, description, publisher, status, category FROM dbo.books ORDER BY Id DESC", con);
            con.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Books.Add(new Book
                {
                    Id = reader.GetInt32(0),
                    title = reader.IsDBNull(1) ? null : reader.GetString(1),
                    author = reader.IsDBNull(2) ? null : reader.GetString(2),
                    description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    publisher = reader.IsDBNull(4) ? null : reader.GetString(4),
                    status = reader.IsDBNull(5) ? null : reader.GetString(5),
                    category = reader.IsDBNull(6) ? null : reader.GetString(6)
                });
            }
        }
    }
}
