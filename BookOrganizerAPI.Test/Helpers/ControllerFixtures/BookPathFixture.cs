using BookOrganizer.Api.Data;
using BookOrganizer.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookOrganizerAPI.Test.Helpers.ControllerFixtures
{
    public class BookPathFixture : IDisposable
    {
        public AudiobookOrganizerContext context;

        private IQueryable<BookPath> mockDbBookPathsSet => new List<BookPath>
        {
            new BookPath
            {
                PathId = 1,
                BookId = 1,
                AuthorId = 1
            },
            new BookPath
            {
                PathId = 2,
                BookId = 3,
                AuthorId = 1
            },
            new BookPath
            {
                PathId = 3,
                BookId = 2,
                AuthorId = 2
            }
        }.AsQueryable();

        public BookPathFixture()
        {
            var builder = new DbContextOptionsBuilder<AudiobookOrganizerContext>();
            builder.UseInMemoryDatabase("AudiobookOrganizer");
            var options = builder.Options;
            context = new AudiobookOrganizerContext(options);
            context.BookPaths.AddRange(mockDbBookPathsSet);
            context.SaveChanges();
        }
        public void Dispose()
        {
            if (context != null)
            {
                context.Dispose();
            }
        }
    }
}