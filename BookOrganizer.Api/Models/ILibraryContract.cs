using BookOrganizer.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookOrganizer.Api.Models
{
    public interface ILibraryContract : IDisposable
    {
        DbSet<Author> Authors { get; set; }
        DbSet<Book> Books { get; set; }
        DbSet<BookPath> BookPaths { get; set; }
        DbSet<FilePath> FilePaths { get; set; }
        Task<int> SaveChangesAsync();
    }
}
