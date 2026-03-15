/******************************************************************************
 * Creator:     Daniel Guglielmo
 * Date:        08/27/2025
 * Description: Path controller file created to allow the fetching of data 
 *              from the FilePath table. 
 * ***************************************************************************/

using BookOrganizer.Api.Data;
using BookOrganizer.Api.Models;
using BookOrganizer.Api.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookOrganizer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilePathController : Controller
    {
        private readonly ILibraryContract _context;

        /// <summary>
        /// Configure the context 
        /// </summary>
        public FilePathController(AudiobookOrganizerContext context)
        {
            _context = context;//new AudiobookOrganizerContext();
        }

        /// <summary>
        /// Return all books in the database
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<FilePath>>> GetAllFilePaths()
        {
            var allFilePaths = await _context.FilePaths.ToListAsync();
            if (allFilePaths == null || allFilePaths.Count == 0)
            {
                return NotFound();
            }
            return Ok(allFilePaths);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FilePath>> GetFilePath(long id)
        {
            var FilePath = await _context.FilePaths.FindAsync(id);
            if (FilePath == null)
            {
                return NotFound();
            }
            return Ok(FilePath);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFilePath(long id, FilePath filePath)
        {
            if (id != filePath.FilePathId)
            {
                return BadRequest("File Path ID doesn't match ID in request");
            }

            var filePathToUpdate = await _context.FilePaths.FindAsync(id);


            if (filePathToUpdate == null)
            {
                return NotFound("File Path record not found");
            }

            filePathToUpdate.Path = filePath.Path;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) //when (!BookExists(id))
            {
                if (!FilePathExists(id))
                {
                    return NotFound("ID not found");
                }
                else
                {
                    throw;
                }

            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<FilePath>> CreateFilePath(FilePath filePath)
        {
            var newFilePath = new FilePath
            {
                Path = filePath.Path
            };
            _context.FilePaths.Add(newFilePath);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFilePath),
                new { id = filePath.FilePathId },
                FilePathToDTO(newFilePath));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilePath(long id)
        {
            var filePath = await _context.FilePaths.FindAsync(id);
            if (filePath == null)
            {
                return NotFound();
            }
            _context.FilePaths.Remove(filePath);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static FilePathDTO FilePathToDTO(FilePath filePath) =>
            new FilePathDTO
            {
                FilePathId = filePath.FilePathId,
                Path = filePath.Path
            };

        private bool FilePathExists(long id)
        {
            return _context.FilePaths.Any(b => b.FilePathId == id);
        }
    }
}
