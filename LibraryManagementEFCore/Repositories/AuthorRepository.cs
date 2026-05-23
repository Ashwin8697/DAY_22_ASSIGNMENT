using LibraryManagementEFCore.Data;
using LibraryManagementEFCore.Models;

namespace LibraryManagementEFCore.Repositories
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(LibraryDbContext context) : base(context)
        {
        }
    }
}