using System.ComponentModel.DataAnnotations;

namespace LibraryManagementEFCore.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required]
        public string? Title { get; set; }

        // Foreign Key
        public int AuthorID { get; set; }

        // Navigation Property
        public Author? Author { get; set; }

        // Many-to-Many Relationship
        public List<Genre>? Genres { get; set; } = new List<Genre>();
    }
}