using LibraryManagementEFCore.Models;

namespace LibraryManagementEFCore.Repositories
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<IEnumerable<Book>> GetBooksWithDetailsAsync();
    }
}