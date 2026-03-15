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
    public class FilePathFixture : IDisposable
    {
        public AudiobookOrganizerContext context;

        private IQueryable<FilePath> mockDbFilePathsSet => new List<FilePath>
        {
            new FilePath
            {
                FilePathId = 1,
                Path = @"C:\Media\AudioBooks\A Bel\Kevin, the Hellbringer"
            },
            new FilePath
            {
                FilePathId = 2,
                Path = @"D:\Media\AudioBooks\Boris Romanovsky\A Student Wants to Live\1 - The Onset"
            },
            new FilePath
            {
                FilePathId = 3,
                Path = @"E:\Media\AudioBooks\Cassius Lange\Manaborn series\Manaborn 1"
            }
        }.AsQueryable();

        public FilePathFixture()
        {
            var builder = new DbContextOptionsBuilder<AudiobookOrganizerContext>();
            builder.UseInMemoryDatabase("AudiobookOrganizer");
            var options = builder.Options;
            context = new AudiobookOrganizerContext(options);
            context.FilePaths.AddRange(mockDbFilePathsSet);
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
