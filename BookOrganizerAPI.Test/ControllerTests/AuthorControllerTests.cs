using BookOrganizer.Api.Controllers;
using BookOrganizer.Api.Models;
using BookOrganizer.Api.Models.Entities;
using BookOrganizerAPI.Test.Helpers.ControllerFixtures;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookOrganizerAPI.Test.ControllerTests
{
    public class AuthorControllerTests : IClassFixture<AuthorFixture>
    {
        AuthorController controller;

        /// <summary>
        /// Create initial in memory dateset for author collection. Fixture will cleanup once all tests have been run
        /// </summary>
        /// <param name="fixture"></param>
        public AuthorControllerTests(AuthorFixture fixture)
        {
            AuthorFixture _fixture = fixture;
            controller = new AuthorController(_fixture.context);
        }

        [Fact]
        public async Task GetAllAuthors()
        {
            var result = await controller.GetAllAuthors();

            Assert.Equal(3, ((List<Author>?)((OkObjectResult)result.Result).Value).Count);
        }

        [Fact]
        public async Task GetAuthorById()
        {
            var result = await controller.GetAuthor(3);

            Assert.Equal("Robert Jordan", ((Author?)((OkObjectResult)result.Result).Value).AuthorName);
        }

        [Fact]
        public async Task GetAuthorByIdResultNotFound()
        {
            var result = await controller.GetAuthor(66);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateAuthorBadRequest()
        {
            var tempAuthor = new Author
            {
                OrganizerAuthorId = 0,
                OpenLibraryAuthorId = "OL2622837A",
                AuthorName = "Dr. Seus",
                AuthorImageId = "5541279"
            };
            var result = await controller.PutAuthor(6, tempAuthor);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Author ID doesn't match ID in request", ((BadRequestObjectResult)result).Value);
        }

        [Fact]
        public async Task UpdateAuthorRecordNotFound()
        {
            var tempAuthor = new Author
            {
                OrganizerAuthorId = 6,
                OpenLibraryAuthorId = "OL2622837A",
                AuthorName = "Dr. Seus",
                AuthorImageId = "5541279"
            };
            var result = await controller.PutAuthor(6, tempAuthor);

            Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Author record not found", ((NotFoundObjectResult)result).Value);
        }

        [Fact]
        public async Task UpdateAuthor()
        {
            var tempAuthor = new Author
            {
                OrganizerAuthorId = 1,
                OpenLibraryAuthorId = "OL1394865A",
                AuthorName = "Brandon Sanderson!",
                AuthorImageId = "14851192"
            };

            var result = await controller.PutAuthor(1,tempAuthor);
            Assert.IsType<NoContentResult>(result);

            var result2 = await controller.GetAuthor(1);
            Assert.Equal("Brandon Sanderson!", ((Author?)((OkObjectResult)result2.Result).Value).AuthorName);
        }

        [Fact]
        public async Task AddAuthor()
        {
            var tempAuthor = new Author
            {
                OrganizerAuthorId = 0,
                OpenLibraryAuthorId = "OL2622837A",
                AuthorName = "Dr. Seus",
                AuthorImageId = "5541279"
            };

            var result = await controller.PostAuthor(tempAuthor);
            Assert.IsType<CreatedAtActionResult>(result.Result);

            AuthorDTO foundAuthor = (AuthorDTO)((CreatedAtActionResult)result.Result).Value;

            Assert.Equal(0, foundAuthor.OrganizerAuthorId);
            Assert.Equal("OL2622837A", foundAuthor.OpenLibraryAuthorId);
            Assert.Equal("Dr. Seus", foundAuthor.AuthorName);
            Assert.Equal("5541279", foundAuthor.AuthorImageId);
        }

        [Fact]
        public async Task DeleteAuthor()
        {
            var result1 = await controller.DeleteAuthor(2);
            Assert.IsType<NoContentResult>(result1);

            var result2 = await controller.GetAuthor(2);
            Assert.IsType<NotFoundResult>(result2.Result);
        }

        [Fact]
        public async Task DeleteAuthorNotFound()
        {
            // Action the delete command
            var result = await controller.DeleteAuthor(88);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
