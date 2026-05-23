using System.ComponentModel.DataAnnotations;

namespace LibraryManagementEFCore.Models
{
    public class Genre
    {
        [Key]
        public int GenreID { get; set; }

        [Required]
        public string Name { get; set; }

        // Many-to-Many
        public List<Book> Books { get; set; } = new List<Book>();
    }
}