using Microsoft.AspNetCore.Mvc;
using POC_File_Management.Data.FileArchivePOC.Data;
using POC_File_Management.Services;
namespace POC_File_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArchiveController : ControllerBase
    {
        private readonly IFileArchiveService _service;
        private readonly IAppDbContext _context;

        public ArchiveController(IFileArchiveService service, IAppDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            var id = await _service.ArchiveFileAsync(stream, file.FileName);
            return Ok(new { FileId = id });
        }

        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(Guid id)
        {
            var asset = await _context.FileAssets.FindAsync(id);
            if (asset == null) return NotFound();

            var stream = await _service.GetFileStreamAsync(id);

            return File(stream, "application/pdf", asset.FileName);
        }

        [HttpPost("extract-text/{id}")]
        public async Task<IActionResult> ExtractText(Guid id)
        {
            var text = await _service.ExtractTextAsync(id);
            return Ok(new { Id = id, ExtractedText = text });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteFileAsync(id);
            return NoContent();
        }

    }
}
