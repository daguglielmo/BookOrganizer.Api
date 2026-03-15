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
    public class AuthorFixture : IDisposable
    {
        public AudiobookOrganizerContext context;

        private IQueryable<Author> mockDbAuthorsSet => new List<Author>
        {
            new Author {
                OrganizerAuthorId = 1,
                OpenLibraryAuthorId = "OL1394865A",
                AuthorName = "Brandon Sanderson",
                AuthorImageId = "14851192"
            },
            new Author {
                OrganizerAuthorId = 2,
                OpenLibraryAuthorId = "OL14953152A",
                AuthorName = "Logan Jacobs",
                AuthorImageId = ""
            },
            new Author {
                OrganizerAuthorId = 3,
                OpenLibraryAuthorId = "OL233594A",
                AuthorName = "Robert Jordan",
                AuthorImageId = "6680409"
            }
        }.AsQueryable();

        public AuthorFixture()
        {
            var builder = new DbContextOptionsBuilder<AudiobookOrganizerContext>();
            builder.UseInMemoryDatabase("AudiobookOrganizer");
            var options = builder.Options;
            context = new AudiobookOrganizerContext(options);
            context.Authors.AddRange(mockDbAuthorsSet);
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
