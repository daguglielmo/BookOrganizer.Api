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
    public class BookFixture : IDisposable
    {
        public AudiobookOrganizerContext context;

        private IQueryable<Book> mockDbBooksSet => new List<Book>
        {
            new Book
                {
                    OrganizerBookId = 1,
                    Asin = "ABCDE12345",
                    AuthorKey = "12345ABCDEF",
                    CoverId = "1A2B3C4D5E",
                    FirstPublishYear = "1999",
                    OpenLibraryBookId = "FEDCBA54321",
                    OpenLibraryWorksLink = @"/works/OL44444444W",
                    PublishDate = new DateOnly(2020, 11, 12),
                    Publisher = "Johnny B. Good",
                    SeriesName = "Test Series",
                    Title = "Some Book Title"
                },
            new Book
                {
                    OrganizerBookId = 2,
                    Asin = "B0BX4PGF8B",
                    AuthorKey = "OL14953152A",
                    CoverId = "15116337",
                    FirstPublishYear = "2023",
                    OpenLibraryBookId = "OL43936333W",
                    OpenLibraryWorksLink = @"/works/OL43936333W",
                    PublishDate = new DateOnly(2023, 2, 28),
                    Publisher = "Logan Jacobs",
                    SeriesName = "Backyard Dungeon",
                    Title = "Backyard Dungeon 2"
                },
            new Book
                {
                    OrganizerBookId = 3,
                    Asin = "",
                    AuthorKey = "OL233594A",
                    CoverId = "603075",
                    FirstPublishYear = "1990",
                    OpenLibraryBookId = "OL7924103W",
                    OpenLibraryWorksLink = @"/works/OL7924103W",
                    PublishDate = new DateOnly(1990, 2, 15),
                    Publisher = "Tor Books",
                    SeriesName = "Wheel of Time (1)",
                    Title = "The Eye of the World"
                }
        }.AsQueryable();

        public BookFixture() 
        {
            var builder = new DbContextOptionsBuilder<AudiobookOrganizerContext>();
            builder.UseInMemoryDatabase("AudiobookOrganizer");
            builder.EnableSensitiveDataLogging();
            var options = builder.Options;
            context = new AudiobookOrganizerContext(options);
            context.Books.AddRange(mockDbBooksSet);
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
