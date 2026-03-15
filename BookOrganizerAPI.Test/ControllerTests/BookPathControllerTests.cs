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
    public class BookPathControllerTests : IClassFixture<BookPathFixture>
    {
        BookPathController controller;

        /// <summary>
        /// Create initial in memory dateset for BookPath collection. Fixture will cleanup once all tests have been run
        /// </summary>
        /// <param name="fixture"></param>
        public BookPathControllerTests(BookPathFixture fixture) 
        {
            BookPathFixture _fixture = fixture;
            controller = new BookPathController(_fixture.context);
        }

        [Fact]
        public async Task GetAllBookPaths()
        {
            var result = await controller.GetAllBookPaths();

            Assert.Equal(3, ((List<BookPath>?)((OkObjectResult)result.Result).Value).Count);
        }


        [Fact]
        public async Task GetBookPathById()
        {
            var result = await controller.GetBookPath(3);

            Assert.Equal(2, ((BookPath?)((OkObjectResult)result.Result).Value).AuthorId);
        }

        [Fact]
        public async Task GetBookPathByIdResultNotFound()
        {
            var result = await controller.GetBookPath(66);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateBookPathBadRequest()
        {
            var tempAuthor = new BookPath
            {
                PathId = 4,
                BookId = 4,
                AuthorId = 4
            };
            var result = await controller.UpdateBookPath(6, tempAuthor);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("BookPath ID doesn't match ID in request", ((BadRequestObjectResult)result).Value);
        }

        [Fact]
        public async Task UpdateBookPathRecordNotFound()
        {
            var tempAuthor = new BookPath
            {
                PathId = 4,
                BookId = 4,
                AuthorId = 4
            };
            var result = await controller.UpdateBookPath(4, tempAuthor);

            Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("BookPath record not found", ((NotFoundObjectResult)result).Value);
        }

        [Fact]
        public async Task UpdateBookPath()
        {
            var tempAuthor = new BookPath
            {
                PathId = 1,
                BookId = 3,
                AuthorId = 1
            };

            var result = await controller.UpdateBookPath(1, tempAuthor);
            Assert.IsType<NoContentResult>(result);

            var result2 = await controller.GetBookPath(1);
            Assert.Equal(3, ((BookPath?)((OkObjectResult)result2.Result).Value).BookId);
        }

        [Fact]
        public async Task AddBookPath()
        {
            var tempBookPath = new BookPath
            {
                PathId = 4,
                BookId = 4,
                AuthorId = 4
            };

            var result = await controller.CreateBookPath(tempBookPath);
            Assert.IsType<CreatedAtActionResult>(result.Result);

            BookPathDTO foundBookPath = (BookPathDTO)((CreatedAtActionResult)result.Result).Value;

            Assert.Equal(4, foundBookPath.PathId);
            Assert.Equal(4, foundBookPath.BookId);
            Assert.Equal(4, foundBookPath.AuthorId);
        }

        [Fact]
        public async Task DeleteBookPath()
        {
            var result1 = await controller.DeleteBookPath(2);
            Assert.IsType<NoContentResult>(result1);

            var result2 = await controller.GetBookPath(2);
            Assert.IsType<NotFoundResult>(result2.Result);
        }

        [Fact]
        public async Task DeleteBookPathNotFound()
        {
            // Action the delete command
            var result = await controller.DeleteBookPath(88);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
