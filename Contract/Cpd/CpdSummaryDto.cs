namespace Contract.Cpd
{
    /// <summary>
    /// DTO for CPD summary data
    /// </summary>
    public class CpdSummaryDto
    {
        public DateOnly DateKey { get; set; }
        public int New { get; set; }
        public int Removed { get; set; }
        public int Changed { get; set; }
    }
}
