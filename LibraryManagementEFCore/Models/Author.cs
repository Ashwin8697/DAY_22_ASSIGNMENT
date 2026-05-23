using System.ComponentModel.DataAnnotations;

namespace LibraryManagementEFCore.Models
{
    public class Author
    {
        [Key]
        public int AuthorID { get; set; }

        [Required]
        public string Name { get; set; }

        public string Bio { get; set; }

        // Navigation Property
        public List<Book> Books { get; set; } = new List<Book>();
    }
}