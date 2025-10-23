
using Contract.Base;

namespace Contract.PicDomainAssignments
{
    public class PicDomainAssignmentImportRequest 
    {
        public byte[] ExcelBytes { set; get; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}