///******************************************************************************
// * Creator:     Daniel Guglielmo
// * Date:        08/27/2025
// * Description: Testing the Book Controller
// * ***************************************************************************/

using BookOrganizer.Api.Controllers;
using BookOrganizer.Api.Data;
using BookOrganizer.Api.Models;
using BookOrganizer.Api.Models.Entities;
using BookOrganizerAPI.Test.Helpers.ControllerFixtures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.InMemory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Sdk;

namespace BookOrganizerAPI.Test.ControllerTests
{
    public class BookControllerTests : IClassFixture<BookFixture>
    {
        BookController controller;

        /// <summary>
        /// Create initial in memory dateset for book collection. Fixture will cleanup once all tests have been run
        /// </summary>
        /// <param name="fixture"></param>
        public BookControllerTests(BookFixture fixture) 
        {
            BookFixture _fixture = fixture;
            controller = new BookController(_fixture.context);
        }

        /// <summary>
        /// Test that GetAllBooks call returns every book
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetAllBooks()
        {
            //var controller = new BookController(_fixture.context);
            var result = await controller.GetAllBooks();

            Assert.Equal(3, ((List<Book>?)((OkObjectResult)result.Result).Value).Count);
        }

        [Fact]
        public async Task GetBookById()
        {
            //var controller = new BookController(_fixture.context);
            var result = await controller.GetBook(3);

            Assert.Equal("The Eye of the World", ((Book?)((OkObjectResult)result.Result).Value).Title);
        }

        [Fact]
        public async Task GetBookByIdResultNotFound()
        {
            var result = await controller.GetBook(66);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateBookBadRequest()
        {
            var tempBook = new Book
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

            };
            var result = await controller.UpdateBook(6,tempBook);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Book ID doesn't match ID in request", ((BadRequestObjectResult)result).Value);
        }

        [Fact]
        public async Task UpdateBookRecordNotFound()
        {
            var tempBook = new Book
            {

                OrganizerBookId = 6,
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

            };
            var result = await controller.UpdateBook(6, tempBook);

            Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Book record not found", ((NotFoundObjectResult)result).Value);
        }

        // Needs a lot of work
        // Google c# unit test throw DbUpdateConcurrencyException
        //[Fact]
        //public async Task UpdateBookUpdateConcurrancyException()
        //{
        //    var tempBook = new Book
        //    {

        //        OrganizerBookId = 3,
        //        Asin = "",
        //        AuthorKey = "OL233594A",
        //        CoverId = "603075",
        //        FirstPublishYear = "1990",
        //        OpenLibraryBookId = "OL7924103W",
        //        OpenLibraryWorksLink = @"/works/OL7924103W",
        //        PublishDate = new DateOnly(1990, 2, 15),
        //        Publisher = "Tor Books",
        //        SeriesName = "Wheel of Time (1)",
        //        Title = "The Eye of the World!"

        //    };
        //    var result = Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => controller.UpdateBook(3, tempBook));//await controller.UpdateBook(6, tempBook);

        //    Assert.IsType<NotFoundObjectResult>(result);
        //    //Assert.Equal("Book record not found", ((NotFoundObjectResult)result).Value);
        //}

        [Fact]
        public async Task UpdateBook()
        {
            var tempBookEdited = new Book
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
                SeriesName = "Wheel of Time (1)!",
                Title = "The Eye of the World"

            };
            var tempBookOriginal = new Book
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

            };
            var result1 = await controller.GetBook(3);
            Assert.Equal("Wheel of Time (1)", ((Book?)((OkObjectResult)result1.Result).Value).SeriesName);

            var result2 = await controller.UpdateBook(3, tempBookEdited);
            Assert.IsType<NoContentResult>(result2);

            var result3 = await controller.GetBook(3);
            Assert.Equal("Wheel of Time (1)!", ((Book?)((OkObjectResult)result3.Result).Value).SeriesName);

            var result4 = await controller.UpdateBook(3, tempBookOriginal);
            Assert.IsType<NoContentResult>(result4);

            var result5 = await controller.GetBook(3);
            Assert.Equal("Wheel of Time (1)", ((Book?)((OkObjectResult)result5.Result).Value).SeriesName);
        }

        [Fact]
        public async Task AddBook()
        {
            var tempBook = new Book
            {
                AuthorKey = "OL22906A",
                CoverId = "663583",
                FirstPublishYear = "1999",
                OpenLibraryBookId = "OL7924103W",
                OpenLibraryWorksLink = @"/works/OL17828410W",
                PublishDate = new DateOnly(1999, 1, 1),
                Publisher = "Kent State University Press",
                //SeriesName = "Wheel of Time (1)",
                Title = "The eyes of Orion"

            };
            var result = await controller.CreateBook(tempBook);
            Assert.IsType<CreatedAtActionResult>(result.Result);

            BookDTO foundBook = (BookDTO)((CreatedAtActionResult)result.Result).Value;
            
            Assert.Equal("OL22906A", foundBook.AuthorKey);
            Assert.Equal("663583", foundBook.CoverId);
            Assert.Equal("1999", foundBook.FirstPublishYear);
            Assert.Equal("OL7924103W", foundBook.OpenLibraryBookId);
            Assert.Equal(@"/works/OL17828410W", foundBook.OpenLibraryWorksLink);
            Assert.Equal(new DateOnly(1999, 1, 1), foundBook.PublishDate);
            Assert.Equal("Kent State University Press", foundBook.Publisher);
            Assert.Equal("The eyes of Orion", foundBook.Title);
        }

        [Fact]
        public async Task DeleteBook()
        {
            // Ensure book exists
            var result1 = await controller.GetBook(1);
            Assert.Equal("Some Book Title", ((Book?)((OkObjectResult)result1.Result).Value).Title);

            // Action the delete command
            var result2 = await controller.DeleteBook(1);
            Assert.IsType<NoContentResult>(result2);

            // Ensure book no longer exists
            var result3 = await controller.GetBook(1);
            Assert.IsType<NotFoundResult>(result3.Result);
        }

        [Fact]
        public async Task DeleteBookNotFound()
        {
            // Action the delete command
            var result2 = await controller.DeleteBook(88);
            Assert.IsType<NotFoundResult>(result2);
        }
    }
}
