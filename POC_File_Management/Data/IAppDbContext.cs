using Microsoft.EntityFrameworkCore;
using POC_File_Management.Models;

namespace POC_File_Management.Data.FileArchivePOC.Data
{
    public interface IAppDbContext
    {
        DbSet<FileAsset> FileAssets { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
