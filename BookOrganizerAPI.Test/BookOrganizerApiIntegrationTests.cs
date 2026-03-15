using BookOrganizer.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Net;

namespace BookOrganizerAPI.Test
{
    public class BookOrganizerApiIntegrationTests
    {
        #region Books
        [Fact]
        public async Task GetAllBooks()
        {
            // Arrange
            var api = new ApiWebApplicationFactory();

            // Act
            var response = await api.CreateClient().GetAsync("/api/book");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetSpecificBook()
        {
            // Arrange
            var api = new ApiWebApplicationFactory();

            // Act
            var response = await api.CreateClient().GetAsync("/api/book/1");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        #endregion
        #region Authors
        [Fact]
        public async Task GetAllAuthors()
        {
            // Arrange
            var api = new ApiWebApplicationFactory();

            // Act
            var response = await api.CreateClient().GetAsync("/api/Author");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetSpecificAuthor()
        {
            // Arrange
            var api = new ApiWebApplicationFactory();

            // Act
            var response = await api.CreateClient().GetAsync("/api/Author/1");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        #endregion
        #region FilePaths
        [Fact]
        public async Task GetAllFilePaths()
        {
            // Arrange
            var api = new ApiWebApplicationFactory();

            // Act
            var response = await api.CreateClient().GetAsync("/api/FilePath");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetSpecificFilePath()
        {
            // Arrange
            var api = new ApiWebApplicationFactory();

            // Act
            var response = await api.CreateClient().GetAsync("/api/FilePath/1");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        #endregion
    }
}
