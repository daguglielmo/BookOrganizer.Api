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
    public class FilePathControllerTests : IClassFixture<FilePathFixture>
    {
        FilePathController controller;

        /// <summary>
        /// Create initial in memory dateset for author collection. Fixture will cleanup once all tests have been run
        /// </summary>
        /// <param name="fixture"></param>
        public FilePathControllerTests(FilePathFixture fixture)
        {
            FilePathFixture _fixture = fixture;
            controller = new FilePathController(_fixture.context);
        }

        [Fact]
        public async Task GetAllFilePaths()
        {
            var result = await controller.GetAllFilePaths();

            Assert.Equal(3, ((List<FilePath>?)((OkObjectResult)result.Result).Value).Count);
        }

        [Fact]
        public async Task GetFilePathById()
        {
            var result = await controller.GetFilePath(3);

            Assert.Equal(@"E:\Media\AudioBooks\Cassius Lange\Manaborn series\Manaborn 1", ((FilePath?)((OkObjectResult)result.Result).Value).Path);
        }

        [Fact]
        public async Task GetFilePathByIdResultNotFound()
        {
            var result = await controller.GetFilePath(66);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateFilePathBadRequest()
        {
            var tempFilePath = new FilePath
            {
                FilePathId = 1,
                Path = @"E:\Media\AudioBooks\Timmy Two Times\Two Times series\Two Times 1"
            };
            var result = await controller.UpdateFilePath(6, tempFilePath);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateFilePathRecordNotFound()
        {
            var tempFilePath = new FilePath
            {
                FilePathId = 6,
                Path = @"E:\Media\AudioBooks\Timmy Two Times\Two Times series\Two Times 1"
            };
            var result = await controller.UpdateFilePath(6, tempFilePath);

            Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("File Path record not found", ((NotFoundObjectResult)result).Value);
        }

        [Fact]
        public async Task UpdateFilePath()
        {
            var tempFilePath = new FilePath
            {
                FilePathId = 1,
                Path = @"E:\Media\AudioBooks\Timmy Two Times\Two Times series\Two Times 1"
            };

            var result = await controller.UpdateFilePath(1, tempFilePath);
            Assert.IsType<NoContentResult>(result);

            var result2 = await controller.GetFilePath(1);
            Assert.Equal(@"E:\Media\AudioBooks\Timmy Two Times\Two Times series\Two Times 1", ((FilePath?)((OkObjectResult)result2.Result).Value).Path);
        }

        [Fact]
        public async Task AddFilePath()
        {
            var tempFilePath = new FilePath
            {
                FilePathId = 4,
                Path = @"G:\Media\AudioBooks\Hondo Jinx\The Wrangler Saga\1 Wrangler"
            };

            var result = await controller.CreateFilePath(tempFilePath);
            Assert.IsType<CreatedAtActionResult>(result.Result);

            FilePathDTO foundFilePath = (FilePathDTO)((CreatedAtActionResult)result.Result).Value;

            Assert.Equal(4, foundFilePath.FilePathId);
            Assert.Equal(@"G:\Media\AudioBooks\Hondo Jinx\The Wrangler Saga\1 Wrangler", foundFilePath.Path);
        }

        [Fact]
        public async Task DeleteFilePath()
        {
            var result1 = await controller.DeleteFilePath(2);
            Assert.IsType<NoContentResult>(result1);

            var result2 = await controller.GetFilePath(2);
            Assert.IsType<NotFoundResult>(result2.Result);
        }

        [Fact]
        public async Task DeleteFilePathNotFound()
        {
            // Action the delete command
            var result = await controller.DeleteFilePath(88);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}

