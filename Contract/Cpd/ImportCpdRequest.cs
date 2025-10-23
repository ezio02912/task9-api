using System.ComponentModel.DataAnnotations;

namespace Contract.Cpd
{
    /// <summary>
    /// Request DTO for CPD import
    /// </summary>
    public class ImportCpdRequest
    {
        [Required]
        public DateOnly DateKey { get; set; }
        
        [Required]
        public byte[] ExcelBytes { get; set; } = null!;
        
        public string? FileName { get; set; }
    }
}
