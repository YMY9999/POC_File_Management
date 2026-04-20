using POC_File_Management.Data.FileArchivePOC.Data;
using POC_File_Management.Models;
using System.Text;
using UglyToad.PdfPig;

namespace POC_File_Management.Services
{
    public class FileArchiveService : IFileArchiveService
    {
        private readonly IAppDbContext _context;
        private readonly string _storageDir;

        public FileArchiveService(IAppDbContext context, IWebHostEnvironment env)
        {
            _context = context;

            _storageDir = Path.Combine(env.ContentRootPath, "InternalStorage");
            if (!Directory.Exists(_storageDir))
            {
                Directory.CreateDirectory(_storageDir);
            }
        }


        public async Task<Guid> ArchiveFileAsync(Stream fileStream, string fileName)
        {
            var id = Guid.NewGuid();
            var path = Path.Combine(_storageDir, $"{id}{Path.GetExtension(fileName)}");

            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                await fileStream.CopyToAsync(fs);
            }

            var asset = new FileAsset { Id = id, FileName = fileName, StoragePath = path, FileSizeInBytes = fileStream.Length };
            _context.FileAssets.Add(asset);
            await _context.SaveChangesAsync();

            return id;
        }

        public async Task<Stream> GetFileStreamAsync(Guid id)
        {
            var asset = await _context.FileAssets.FindAsync(id);
            if (asset == null) throw new FileNotFoundException();
            return new FileStream(asset.StoragePath, FileMode.Open, FileAccess.Read);
        }

        public async Task DeleteFileAsync(Guid id)
        {
            var asset = await _context.FileAssets.FindAsync(id);
            if (asset != null)
            {
                if (File.Exists(asset.StoragePath)) File.Delete(asset.StoragePath);
                _context.FileAssets.Remove(asset);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<string> ExtractTextAsync(Guid id)
        {
            var asset = await _context.FileAssets.FindAsync(id);
            if (asset == null) return "File not found";
            var text = new StringBuilder();

            await Task.Run(() =>
            {
                using var document = PdfDocument.Open(asset.StoragePath);
                foreach (var page in document.GetPages())
                {
                    text.AppendLine(page.Text);
                }
            });

            asset.ExtractedText = text.ToString();
            await _context.SaveChangesAsync();

            return asset.ExtractedText;
        }

    }
}

