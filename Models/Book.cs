using System.ComponentModel.DataAnnotations;

namespace Books_Management_System.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(50)]
        public string? title { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(50)]
        public string? author { get; set; }

        [StringLength(50)]
        public string? description { get; set; }

        [StringLength(50)]
        public string? publisher { get; set; }

        [StringLength(50)]
        public string? status { get; set; }

        [StringLength(50)]
        public string? category { get; set; }
    }
}
