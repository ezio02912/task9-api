

namespace Contract.PicDomainAssignments
{
    public class PicDomainAssignmentExcelDto
    {
       public List<string> PicNames { get; set; } = new List<string>();
       public List<string> Domains { get; set; } = new List<string>();
       public DateTime StartDate { get; set; }
       public DateTime? EndDate { get; set; }
    }
}