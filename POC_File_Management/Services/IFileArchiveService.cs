namespace POC_File_Management.Services
{
    public interface IFileArchiveService
    {
        Task<Guid> ArchiveFileAsync(Stream fileStream, string fileName);
        Task<Stream> GetFileStreamAsync(Guid id);
        Task DeleteFileAsync(Guid id);
        Task<string> ExtractTextAsync(Guid id);
    }
}
