using LibraryManagementEFCore.Data;
using LibraryManagementEFCore.Models;

namespace LibraryManagementEFCore.Repositories
{
    public class GenreRepository : GenericRepository<Genre>, IGenreRepository
    {
        public GenreRepository(LibraryDbContext context) : base(context)
        {
        }
    }
}