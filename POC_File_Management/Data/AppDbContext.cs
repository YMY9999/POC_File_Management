using Microsoft.EntityFrameworkCore;
using POC_File_Management.Models;

namespace POC_File_Management.Data
{
    namespace FileArchivePOC.Data
    {
        public class AppDbContext : DbContext, IAppDbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

            public DbSet<FileAsset> FileAssets { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
            }
        }


    }
}
