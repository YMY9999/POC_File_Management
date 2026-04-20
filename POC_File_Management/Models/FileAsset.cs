using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POC_File_Management.Models
{
    public class FileAsset
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string StoragePath { get; set; } = string.Empty;

        public long FileSizeInBytes { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? ExtractedText { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }
}
